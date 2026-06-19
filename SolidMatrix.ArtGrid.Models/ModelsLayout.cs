using SkiaSharp;
using System.Text.Json.Serialization;

namespace SolidMatrix.ArtGrid.Models;

public class ModelsLayout : IDisposable
{
    public string Name { get; set; } = string.Empty;

    public int Width { get; set; }

    public int Height { get; set; }

    public float Resolution { get; set; }

    public float FontSize { get; set; }

    [JsonIgnore]
    public SKImage ModelTexture { get; set; } = default!;

    public string ModelTexturePath { get; set; } = default!;

    [JsonIgnore]
    public SKImage ModelCover { get; set; } = default!;

    public string ModelCoverPath { get; set; } = default!;

    public SKRect ModelRect { get; set; }

    public SKRect ColorRect { get; set; }

    public void Dispose()
    {
        ModelCover?.Dispose();
        ModelTexture?.Dispose();
        GC.SuppressFinalize(this);
    }
}