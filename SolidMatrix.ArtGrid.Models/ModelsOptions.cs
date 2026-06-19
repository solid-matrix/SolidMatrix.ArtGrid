using SkiaSharp;

namespace SolidMatrix.ArtGrid.Models;

public class ModelsOptions
{
    public static readonly ModelsOptions Default = new();

    /// <summary>Directory path containing model layout JSON files and their assets.</summary>
    public string ModelsPath { get; set; } = "./Models/";

    /// <summary>Maximum pattern image dimension (width or height) after resize.</summary>
    public int MaxPatternDimension { get; set; } = 4000;

    /// <summary>JPEG save quality (1-100).</summary>
    public int SaveQuality { get; set; } = 80;

    /// <summary>Default typeface for the label overlay.</summary>
    public SKTypeface TextTypeface { get; set; } = SKTypeface.FromFamilyName("Microsoft Yahei");
}