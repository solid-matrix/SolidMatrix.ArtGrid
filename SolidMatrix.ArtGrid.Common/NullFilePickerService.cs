namespace SolidMatrix.ArtGrid.Common;

public sealed class NullFilePickerService : IFilePickerService
{
    public static readonly NullFilePickerService Instance = new();

    private NullFilePickerService()
    {
    }

    public Task<IReadOnlyList<string>> OpenFilesAsync(FilePickerRequest request)
    {
        return Task.FromResult<IReadOnlyList<string>>([]);
    }

    public Task<string?> SaveFileAsync(FilePickerRequest request)
    {
        return Task.FromResult<string?>(null);
    }
}
