using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkiaSharp;
using SolidMatrix.ArtGrid.Common;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace SolidMatrix.ArtGrid.Models;

public sealed partial class ModelsViewModel : ObservableObject, IDisposable
{
    private readonly LayoutViewModel _layout;
    private readonly IFilePickerService _filePicker;

    // ── Observable properties ──────────────────────────────────────

    [ObservableProperty]
    public partial IReadOnlyList<ModelsLayout>? Layouts { get; set; }

    [ObservableProperty]
    public partial ModelsLayout? SelectedLayout { get; set; }

    partial void OnSelectedLayoutChanged(ModelsLayout? value)
    {
        TriggerRedraw();
    }

    [ObservableProperty]
    public partial PatternRepeatMode RepeatMode { get; set; } = PatternRepeatMode.Tile;

    partial void OnRepeatModeChanged(PatternRepeatMode value) => TriggerRedraw();

    [ObservableProperty]
    public partial PatternRotation Rotation { get; set; } = PatternRotation.None;

    partial void OnRotationChanged(PatternRotation value) => TriggerRedraw();

    [ObservableProperty]
    public partial bool IsLabelShown { get; set; } = true;

    partial void OnIsLabelShownChanged(bool value) => TriggerRedraw();

    [ObservableProperty]
    public partial float ModelScale { get; set; } = 1.0f;

    partial void OnModelScaleChanged(float value) => TriggerRedraw();

    [ObservableProperty]
    public partial float ModelTransX { get; set; }

    partial void OnModelTransXChanged(float value) => TriggerRedraw();

    [ObservableProperty]
    public partial float ModelTransY { get; set; }

    partial void OnModelTransYChanged(float value) => TriggerRedraw();

    [ObservableProperty]
    public partial float ColorScale { get; set; } = 1.0f;

    partial void OnColorScaleChanged(float value) => TriggerRedraw();

    [ObservableProperty]
    public partial float ColorTransX { get; set; }

    partial void OnColorTransXChanged(float value) => TriggerRedraw();

    [ObservableProperty]
    public partial float ColorTransY { get; set; }

    partial void OnColorTransYChanged(float value) => TriggerRedraw();

    [ObservableProperty]
    public partial SKImage? Pattern { get; set; }

    partial void OnPatternChanged(SKImage? value) => TriggerRedraw();

    [ObservableProperty]
    public partial string PatternPath { get; set; } = string.Empty;

    partial void OnPatternPathChanged(string value) => TriggerRedraw();

    // ── ComboBox display lists ─────────────────────────────────────

    public List<EnumDisplay<PatternRepeatMode>> RepeatModes { get; } =
    [
        new(PatternRepeatMode.Tile, "平接"),
        new(PatternRepeatMode.Link, "跳接"),
        new(PatternRepeatMode.Border, "定位"),
        new(PatternRepeatMode.Single, "独幅"),
    ];

    public List<EnumDisplay<PatternRotation>> Rotations { get; } =
    [
        new(PatternRotation.None, "默认"),
        new(PatternRotation.Rotate90, "旋转90度"),
        new(PatternRotation.Rotate180, "旋转180度"),
        new(PatternRotation.Rotate270, "旋转270度"),
    ];

    // ── Public API ─────────────────────────────────────────────────

    /// <summary>Raised when the view should redraw the SkiaCanvas.</summary>
    public event Action? RedrawRequested;

    /// <summary>Design-time constructor.</summary>
    public ModelsViewModel() : this(new LayoutViewModel(), NullFilePickerService.Instance)
    {
    }

    public ModelsViewModel(LayoutViewModel shell, IFilePickerService filePicker)
    {
        _layout = shell;
        _filePicker = filePicker;

        _layout.SetStatusText(Strings.StatusReady);

        // Auto-load layouts on startup
        _ = LoadLayoutsInternalAsync();
    }

    public void PaintPreview(SKCanvas canvas, float width, float height)
    {
        if (SelectedLayout == null) return;

        var value = ComputeRenderValue();
        ModelsRenderer.Render(canvas, width, height, SelectedLayout, value);
    }

    // ── Commands ───────────────────────────────────────────────────

    /// <summary>Reload layouts from disk. Called automatically on startup.</summary>
    [RelayCommand]
    private async Task LoadLayoutsAsync()
    {
        await LoadLayoutsInternalAsync();
    }

    [RelayCommand]
    private void Reset()
    {
        RepeatMode = PatternRepeatMode.Tile;
        Rotation = PatternRotation.None;
        IsLabelShown = true;
        ModelScale = 1f;
        ModelTransX = 0f;
        ModelTransY = 0f;
        ColorScale = 1f;
        ColorTransX = 0f;
        ColorTransY = 0f;
        Pattern = null;
        PatternPath = string.Empty;
    }

    [RelayCommand]
    private async Task SaveJpgAsync(string path)
    {
        if (SelectedLayout == null || Pattern == null) return;

        _layout.SetStatusText(Strings.StatusGenerating);
        _layout.SetBusy(true);
        _layout.SetProgressValue(0);

        try
        {
            await Task.Run(() =>
            {
                using var bmp = new SKBitmap(
                    SelectedLayout.Width, SelectedLayout.Height,
                    SKColorType.Rgba8888, SKAlphaType.Opaque);

                using (var canvas = new SKCanvas(bmp))
                {
                    ModelsRenderer.Render(canvas, bmp.Width, bmp.Height, SelectedLayout, ComputeRenderValue());
                }

                using var data = bmp.Encode(SKEncodedImageFormat.Jpeg, ModelsOptions.Default.SaveQuality);
                var span = data.AsSpan();
                using var file = File.Open(path, FileMode.Create, FileAccess.Write);
                file.Write(span);
            });

            _layout.SetStatusText(Strings.StatusSaved);
        }
        catch (Exception ex)
        {
            Debug.Print(ex.Message);
            _layout.SetStatusText(Strings.StatusError(ex.Message));
        }
        finally
        {
            _layout.SetBusy(false);
            _layout.SetProgressValue(0);
        }
    }

    [RelayCommand]
    private async Task LoadPatternAsync(string path)
    {
        float resolution = 0;
        var img = await Task.Run(() => ModelsRenderer.LoadPatternImage(path, out resolution));

        if (img == null)
        {
            _layout.SetStatusText(Strings.StatusError("无法加载文件"));
            return;
        }

        Pattern = img;
        PatternPath = path;

        if (SelectedLayout != null)
        {
            ModelScale = SelectedLayout.Resolution / resolution;

            ColorScale = Math.Max(
                Math.Min(
                    SelectedLayout.ColorRect.Width / img.Width,
                    SelectedLayout.ColorRect.Height / img.Height),
                SelectedLayout.Resolution / resolution);
        }
    }

    // ── Internal helpers ───────────────────────────────────────────

    private async Task LoadLayoutsInternalAsync()
    {
        try
        {
            var dirPath = ModelsOptions.Default.ModelsPath;
            if (!Directory.Exists(dirPath))
            {
                Debug.Print($"Models directory not found: {dirPath}");
                return;
            }

            var layouts = await ModelsRenderer.LoadLayoutsAsync(dirPath);
            Layouts = layouts;
            if (layouts.Length > 0)
            {
                SelectedLayout = layouts[0];
            }
        }
        catch (Exception ex)
        {
            Debug.Print($"Failed to load layouts: {ex.Message}");
        }
    }

    private ModelsRenderValue ComputeRenderValue()
    {
        return new ModelsRenderValue
        {
            Pattern = Pattern,
            Label = IsLabelShown && Pattern != null
                ? Path.GetFileNameWithoutExtension(PatternPath)
                : null,
            RepeatMode = RepeatMode,
            Rotation = Rotation,
            ModelScale = ModelScale,
            ModelTransX = ModelTransX,
            ModelTransY = ModelTransY,
            ColorScale = ColorScale,
            // FIXED: original bug assigned ColorScale to both ColorTransX/Y
            ColorTransX = ColorTransX,
            ColorTransY = ColorTransY,
        };
    }

    private void TriggerRedraw()
    {
        RedrawRequested?.Invoke();
    }

    public void Dispose()
    {
        Pattern?.Dispose();
    }
}