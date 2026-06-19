using SkiaSharp;

namespace SolidMatrix.ArtGrid.Models;

public class ModelsRenderValue
{
    public SKImage? Pattern { get; set; }

    public string? Label { get; set; }

    public PatternRepeatMode RepeatMode { get; set; }

    public PatternRotation Rotation { get; set; }

    public float ModelScale { get; set; }

    public float ModelTransX { get; set; }

    public float ModelTransY { get; set; }

    public float ColorScale { get; set; }

    public float ColorTransX { get; set; }

    public float ColorTransY { get; set; }
}