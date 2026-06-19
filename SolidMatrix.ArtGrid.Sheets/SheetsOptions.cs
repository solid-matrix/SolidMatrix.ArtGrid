using SkiaSharp;

namespace SolidMatrix.ArtGrid.Sheets;

public class SheetsOptions
{
    public static readonly SheetsOptions Default = new();

    public float Width { get; set; } = 2100;

    public float Height { get; set; } = 2970;

    public SKColor BackgroundColor { get; set; } = SKColors.White;

    public SKRect ImageBounds { get; set; } = new SKRect(100, 100, 2000, 2650);

    public SKRect TextBounds { get; set; } = new SKRect(100, 2650, 2000, 2870);

    public float TextFontSize { get; set; } = 160.0f;

    public SKColor TextColor { get; set; } = SKColors.Black;

    public SKTypeface TextTypeface { get; set; } = SKTypeface.FromFamilyName("Microsoft Yahei");

    public float PageWidthPoints { get; set; } = 595.0f;

    public float PageHeightPoints { get; set; } = 842.0f;

    public int SaveQuality { get; set; } = 90;
}
