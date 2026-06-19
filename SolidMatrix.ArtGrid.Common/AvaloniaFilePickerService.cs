using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;

namespace SolidMatrix.ArtGrid.Common;

public sealed class AvaloniaFilePickerService : IFilePickerService
{
    public async Task<IReadOnlyList<string>> OpenFilesAsync(FilePickerRequest request)
    {
        var storageProvider = GetStorageProvider();
        if (storageProvider is null)
            return [];

        var files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = request.Title,
            AllowMultiple = request.AllowMultiple,
            FileTypeFilter = ToFilePickerFileTypes(request.FileTypes),
        });

        return files
            .Select(file => file.TryGetLocalPath())
            .Where(path => path is not null)
            .Select(path => path!)
            .ToArray();
    }

    public async Task<string?> SaveFileAsync(FilePickerRequest request)
    {
        var storageProvider = GetStorageProvider();
        if (storageProvider is null)
            return null;

        var file = await storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = request.Title,
            SuggestedFileName = request.SuggestedFileName,
            DefaultExtension = request.DefaultExtension,
            FileTypeChoices = ToFilePickerFileTypes(request.FileTypes),
        });

        return file?.TryGetLocalPath();
    }

    private static IStorageProvider? GetStorageProvider()
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            return null;

        return desktop.MainWindow?.StorageProvider;
    }

    private static IReadOnlyList<FilePickerFileType>? ToFilePickerFileTypes(IReadOnlyList<FilePickerTypeFilter> fileTypes)
    {
        if (fileTypes.Count == 0)
            return null;

        return fileTypes
            .Select(fileType => new FilePickerFileType(fileType.Name)
            {
                Patterns = fileType.Patterns,
            })
            .ToArray();
    }
}
