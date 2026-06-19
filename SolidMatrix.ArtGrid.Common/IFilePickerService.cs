namespace SolidMatrix.ArtGrid.Common;

public interface IFilePickerService
{
    Task<IReadOnlyList<string>> OpenFilesAsync(FilePickerRequest request);

    Task<string?> SaveFileAsync(FilePickerRequest request);
}

public sealed record FilePickerRequest
{
    public string? Title { get; init; }

    public bool AllowMultiple { get; init; }

    public string? SuggestedFileName { get; init; }

    public string? DefaultExtension { get; init; }

    public IReadOnlyList<FilePickerTypeFilter> FileTypes { get; init; } = [];
}

public sealed record FilePickerTypeFilter(string Name, IReadOnlyList<string> Patterns);
