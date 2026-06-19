using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace SolidMatrix.ArtGrid.Models;

public sealed partial class ModelsView : UserControl
{
    public ModelsViewModel ViewModel { get; }

    private readonly Action _redrawHandler;

    public ModelsView() : this(App.Services.GetRequiredService<ModelsViewModel>())
    {
    }

    public ModelsView(ModelsViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = ViewModel;
        InitializeComponent();

        // Bridge SkiaCanvas.Paint to the ViewModel
        Canvas.Paint = (canvas, width, height) => ViewModel.PaintPreview(canvas, (float)width, (float)height);

        // Wire redraw requests from the ViewModel
        _redrawHandler = () => Avalonia.Threading.Dispatcher.UIThread.Post(() => Canvas.Invalidate());
        ViewModel.RedrawRequested += _redrawHandler;

        // Drag-drop on the whole UserControl
        AddHandler(DragDrop.DragOverEvent, DragOver);
        AddHandler(DragDrop.DropEvent, DropFile);

        DetachedFromVisualTree += OnDetached;
    }

    private void OnDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        ViewModel.RedrawRequested -= _redrawHandler;
        DetachedFromVisualTree -= OnDetached;
    }

    private void DragOver(object? sender, DragEventArgs e)
    {
        if (e.DataTransfer.Contains(DataFormat.File) && e.DataTransfer.TryGetFiles()?.Count() == 1)
        {
            e.DragEffects = DragDropEffects.Copy | DragDropEffects.Link;
        }
        else
        {
            e.DragEffects = DragDropEffects.None;
        }
        e.Handled = true;
    }

    private void DropFile(object? sender, DragEventArgs e)
    {
        if (!e.DataTransfer.Contains(DataFormat.File))
            return;

        var files = e.DataTransfer.TryGetFiles();
        if (files is null)
            return;

        var path = files
            .Select(f => f.TryGetLocalPath())
            .FirstOrDefault(p => p is not null);

        if (path is not null)
        {
            ViewModel.LoadPatternCommand.Execute(path);
        }

        e.Handled = true;
    }

    private async void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedLayout == null || ViewModel.Pattern == null)
            return;

        var storageProvider = TopLevel.GetTopLevel(this)?.StorageProvider;
        if (storageProvider == null) return;

        var patternDir = Path.GetDirectoryName(ViewModel.PatternPath);
        var folder = patternDir != null
            ? await storageProvider.TryGetFolderFromPathAsync(new Uri(patternDir))
            : null;
        var patternName = Path.GetFileNameWithoutExtension(ViewModel.PatternPath);

        var options = new FilePickerSaveOptions
        {
            Title = Strings.SaveFileTitle,
            SuggestedFileName = $"{patternName}-model",
            DefaultExtension = "jpg",
            SuggestedStartLocation = folder,
            FileTypeChoices =
            [
                new FilePickerFileType(Strings.JpegFilter) { Patterns = ["*.jpg", "*.jpeg"] },
                new FilePickerFileType(Strings.AllFilesFilter) { Patterns = ["*.*"] },
            ],
        };

        using var result = await storageProvider.SaveFilePickerAsync(options);
        var path = result?.Path.LocalPath;
        if (path is null) return;

        _ = ViewModel.SaveJpgCommand.ExecuteAsync(path);
    }
}