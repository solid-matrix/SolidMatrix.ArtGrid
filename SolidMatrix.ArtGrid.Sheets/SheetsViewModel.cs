using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkiaSharp;
using SolidMatrix.ArtGrid.Common;
using System.Collections.ObjectModel;

namespace SolidMatrix.ArtGrid.Sheets;

public sealed partial class SheetsViewModel : ObservableObject, IDisposable
{
    private readonly LayoutViewModel _layout;

    private readonly IFilePickerService _filePicker;

    private readonly SheetsOptions _options = SheetsOptions.Default;

    private SKImage? _previewImage;

    private readonly object _previewLock = new();

    private CancellationTokenSource? _loadCts;

    public ObservableCollection<string> ImagePaths { get; } = new();

    public bool HasFiles => ImagePaths.Count > 0;

    [ObservableProperty]
    public partial string Prefix { get; set; } = "D#";

    [ObservableProperty]
    public partial string Suffix { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int SelectedIndex { get; set; } = -1;

    partial void OnSelectedIndexChanged(int value)
    {
        _ = LoadPreviewAsync();
    }

    partial void OnPrefixChanged(string value)
    {
        TriggerRedraw();
    }

    partial void OnSuffixChanged(string value)
    {
        TriggerRedraw();
    }

    public event Action? RedrawRequested;

    public SheetsViewModel() : this(new LayoutViewModel(), NullFilePickerService.Instance)
    {
    }

    public SheetsViewModel(LayoutViewModel shell, IFilePickerService filePicker)
    {
        _layout = shell;
        _filePicker = filePicker;

        _layout.SetStatusText(Strings.StatusReady);

        ImagePaths.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(HasFiles));
            ClearCommand.NotifyCanExecuteChanged();
            SaveCommand.NotifyCanExecuteChanged();
        };
    }

    public void AddImagePaths(IEnumerable<string> paths)
    {
        var selectedPath = SelectedPath;
        var sortedPaths = ImagePaths
            .Concat(paths)
            .Distinct()
            .Order(NaturalSortComparer.Instance)
            .ToArray();

        ImagePaths.Clear();
        foreach (var path in sortedPaths)
            ImagePaths.Add(path);

        if (ImagePaths.Count == 0)
        {
            SelectedIndex = -1;
            _ = LoadPreviewAsync();
        }
        else if (selectedPath is not null && ImagePaths.IndexOf(selectedPath) is var newIndex && newIndex >= 0)
        {
            SelectedIndex = newIndex;
            _ = LoadPreviewAsync();
        }
        else if (SelectedIndex < 0 || SelectedIndex >= ImagePaths.Count)
        {
            SelectedIndex = 0;
        }
        else
        {
            _ = LoadPreviewAsync();
        }

        ClearCommand.NotifyCanExecuteChanged();
        SaveCommand.NotifyCanExecuteChanged();
    }

    private string? SelectedPath => SelectedIndex >= 0 && SelectedIndex < ImagePaths.Count
        ? ImagePaths[SelectedIndex]
        : null;

    private string GetTextFromPath(string path)
    {
        return $"{Prefix}{Path.GetFileNameWithoutExtension(path)}{Suffix}";
    }

    private async Task LoadPreviewAsync()
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = new CancellationTokenSource();
        var token = _loadCts.Token;

        lock (_previewLock)
        {
            _previewImage?.Dispose();
            _previewImage = null;
        }

        var path = SelectedPath;
        if (path is null)
        {
            TriggerRedraw();
            return;
        }

        SKImage? image = null;
        try
        {
            image = await SheetsRenderer.LoadPreviewImageAsync(path, token);
            token.ThrowIfCancellationRequested();

            lock (_previewLock)
            {
                _previewImage?.Dispose();
                _previewImage = image;
                image = null;
            }
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception)
        {
            lock (_previewLock)
            {
                _previewImage?.Dispose();
                _previewImage = null;
            }
        }
        finally
        {
            image?.Dispose();
        }

        TriggerRedraw();
    }

    public void PaintPreview(SKCanvas canvas, float width, float height)
    {
        lock (_previewLock)
        {
            if (_previewImage is null || SelectedPath is null)
                return;

            var text = GetTextFromPath(SelectedPath);
            SheetsRenderer.Render(canvas, _options, _previewImage, text, width, height);
        }
    }

    private void TriggerRedraw()
    {
        RedrawRequested?.Invoke();
    }

    [RelayCommand]
    private async Task Add()
    {
        var paths = await _filePicker.OpenFilesAsync(new FilePickerRequest
        {
            Title = Strings.AddImagesTitle,
            AllowMultiple = true,
            FileTypes =
            [
                new FilePickerTypeFilter(Strings.ImageFilesFilter, ["*.jpg", "*.jpeg", "*.png", "*.bmp", "*.tif", "*.tiff", "*.gif"]),
            ],
        });

        if (paths.Count > 0)
            AddImagePaths(paths);
    }

    [RelayCommand(CanExecute = nameof(HasFiles))]
    private async Task Save()
    {
        var path = await _filePicker.SaveFileAsync(new FilePickerRequest
        {
            Title = Strings.SavePdfTitle,
            SuggestedFileName = "-色卡",
            DefaultExtension = "pdf",
            FileTypes =
            [
                new FilePickerTypeFilter(Strings.PdfFilter, ["*.pdf"]),
            ],
        });

        if (path is not null)
            await SaveToFileAsync(path);
    }

    [RelayCommand(CanExecute = nameof(HasFiles))]
    private void Clear()
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = null;

        ImagePaths.Clear();
        SelectedIndex = -1;

        lock (_previewLock)
        {
            _previewImage?.Dispose();
            _previewImage = null;
        }

        TriggerRedraw();
    }

    public async Task SaveToFileAsync(string savePath)
    {
        _layout.SetStatusText(Strings.StatusGenerating);
        _layout.SetBusy(true);
        _layout.SetProgressValue(0);

        try
        {
            var paths = ImagePaths.ToList();
            var lastUpdate = DateTime.MinValue;
            const int updateIntervalMs = 200;

            await SheetsRenderer.SavePdfAsync(savePath, paths, _options, GetTextFromPath, (current, total) =>
            {
                var now = DateTime.UtcNow;
                if ((now - lastUpdate).TotalMilliseconds < updateIntervalMs && current != total)
                    return;

                var progress = 100 * current / total;
                lastUpdate = now;

                _layout.SetStatusText(Strings.StatusGeneratingProgress(current, total));
                _layout.SetProgressValue(progress);
            });

            _layout.SetStatusText(Strings.StatusSaved);
        }
        catch (Exception ex)
        {
            _layout.SetStatusText(Strings.StatusError(ex.Message));
        }
        finally
        {
            _layout.SetBusy(false);
        }
    }

    public void Dispose()
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = null;

        lock (_previewLock)
        {
            _previewImage?.Dispose();
            _previewImage = null;
        }
    }
}
