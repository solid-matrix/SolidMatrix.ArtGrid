using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;

namespace SolidMatrix.ArtGrid.Sheets;

public sealed partial class SheetsView : UserControl
{
    public SheetsViewModel ViewModel { get; }

    public SheetsView() : this(App.Services.GetRequiredService<SheetsViewModel>())
    {
    }

    public SheetsView(SheetsViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = ViewModel;
        InitializeComponent();
        ViewModel.RedrawRequested += RedrawHandler;
    }

    private void RedrawHandler()
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() => Canvas.Invalidate());
    }

    private void Canvas_Paint(SKCanvas canvas, double width, double height)
    {
        ViewModel.PaintPreview(canvas, (float)width, (float)height);
    }

    private void OnDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        ViewModel.RedrawRequested -= RedrawHandler;
        DetachedFromVisualTree -= OnDetached;
    }

    private void ListBox_DragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = e.DataTransfer.Contains(DataFormat.File) ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private void ListBox_Drop(object? sender, DragEventArgs e)
    {
        if (!e.DataTransfer.Contains(DataFormat.File))
            return;

        var files = e.DataTransfer.TryGetFiles();
        if (files is null)
            return;

        var paths = files
            .Where(f => f.TryGetLocalPath() is not null)
            .Select(f => f.TryGetLocalPath()!)
            .ToArray();
        if (paths.Length > 0)
            ViewModel.AddImagePaths(paths);
    }
}
