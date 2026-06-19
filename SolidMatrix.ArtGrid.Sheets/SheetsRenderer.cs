using NetVips;
using SkiaSharp;
using VipsImage = NetVips.Image;

namespace SolidMatrix.ArtGrid.Sheets;

public static class SheetsRenderer
{
    private const int PreviewMaxDimension = 800;

    public static Task<SKImage> LoadPreviewImageAsync(string path, CancellationToken ct = default)
    {
        return Task.Run(() =>
        {
            ct.ThrowIfCancellationRequested();
            var result = LoadImageInternal(path, PreviewMaxDimension);
            ct.ThrowIfCancellationRequested();
            return result;
        }, ct);
    }

    public static Task SavePdfAsync(
        string savePath,
        IReadOnlyList<string> paths,
        SheetsOptions options,
        Func<string, string> textFactory,
        Action<int, int>? progress = null)
    {
        return Task.Run(() =>
        {
            using var file = File.Open(savePath, FileMode.Create, FileAccess.Write);
            var meta = new SKDocumentPdfMetadata(72, options.SaveQuality);
            using var doc = SKDocument.CreatePdf(file, meta);

            for (int i = 0; i < paths.Count; i++)
            {
                var path = paths[i];
                var text = textFactory(path);

                using var img = LoadImageInternal(path);
                using var canvas = doc.BeginPage(options.PageWidthPoints, options.PageHeightPoints);
                canvas.Clear(options.BackgroundColor);
                Render(canvas, options, img, text, options.PageWidthPoints, options.PageHeightPoints);
                doc.EndPage();

                progress?.Invoke(i + 1, paths.Count);
            }

            doc.Close();
        });
    }

    public static void Render(SKCanvas canvas, SheetsOptions options, SKImage image, string text, float canvasWidth, float canvasHeight)
    {
        canvas.Save();

        canvas.Uniform(canvasWidth, canvasHeight, options.Width, options.Height);
        canvas.ClipRect(new SKRect(0, 0, options.Width, options.Height));

        using var bgPaint = new SKPaint { Color = options.BackgroundColor };
        canvas.DrawRect(new SKRect(0, 0, options.Width, options.Height), bgPaint);

        canvas.DrawImageFitContain(image, options.ImageBounds);

        using var textPaint = new SKPaint
        {
            Color = options.TextColor,
            IsAntialias = true,
        };
        using var font = new SKFont(options.TextTypeface, options.TextFontSize);

        font.MeasureText(text, out SKRect textBounds, textPaint);
        float textX = (options.TextBounds.Left + options.TextBounds.Right) / 2;
        float textY = (options.TextBounds.Top + options.TextBounds.Bottom) / 2 + textBounds.Height / 2;

        canvas.DrawText(text, textX, textY, SKTextAlign.Center, font, textPaint);
        canvas.Restore();
    }

    public static void Uniform(this SKCanvas canvas, float actualWidth, float actualHeight, float referenceWidth, float referenceHeight)
    {
        float scaleX = actualWidth / referenceWidth;
        float scaleY = actualHeight / referenceHeight;
        float scale = Math.Min(scaleX, scaleY);

        float scaledWidth = referenceWidth * scale;
        float scaledHeight = referenceHeight * scale;
        float offsetX = (actualWidth - scaledWidth) / 2;
        float offsetY = (actualHeight - scaledHeight) / 2;

        canvas.Translate(offsetX, offsetY);
        canvas.Scale(scale);
    }

    public static void DrawImageFitContain(this SKCanvas canvas, SKImage img, SKRect rect)
    {
        float srcAspect = (float)img.Width / img.Height;
        float dstAspect = rect.Width / rect.Height;

        float width, height;
        if (srcAspect > dstAspect)
        {
            width = rect.Width;
            height = img.Height * rect.Width / img.Width;
        }
        else
        {
            width = img.Width * rect.Height / img.Height;
            height = rect.Height;
        }

        float x = rect.Left + (rect.Width - width) / 2;
        float y = rect.Top + (rect.Height - height) / 2;

        var dstRect = new SKRect(x, y, x + width, y + height);

        using var paint = new SKPaint { IsAntialias = true };
        canvas.DrawImage(img, dstRect, new SKSamplingOptions(SKCubicResampler.Mitchell), paint);
    }

    private static SKImage LoadImageInternal(string path, int maxDimension = 0)
    {
        using var vipsImage = VipsImage.NewFromFile(path, access: Enums.Access.Random);
        using var rotated = vipsImage.Autorot();

        if (maxDimension > 0 && (rotated.Width > maxDimension || rotated.Height > maxDimension))
        {
            double scale = Math.Min(1.0, (double)maxDimension / Math.Max(rotated.Width, rotated.Height));
            using var resized = rotated.Resize(scale);
            return CreateImageFromVips(resized);
        }

        return CreateImageFromVips(rotated);
    }

    private static SKImage CreateImageFromVips(VipsImage image)
    {
        // Convert to sRGB first.  This always produces exactly 3 bands (R, G, B)
        // regardless of input colour space (GRAY, CMYK, LAB, …).
        var srgb = image.Colourspace(Enums.Interpretation.Srgb);
        // Append a 255 alpha channel.  AddAlpha is safe: returns original if alpha exists.
        var rgba = srgb.AddAlpha();

        try
        {
            var pixels = rgba.WriteToMemory<byte>();
            var info = new SKImageInfo(rgba.Width, rgba.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
            var handle = System.Runtime.InteropServices.GCHandle.Alloc(pixels, System.Runtime.InteropServices.GCHandleType.Pinned);
            var pixmap = new SKPixmap(info, handle.AddrOfPinnedObject());
            return SKImage.FromPixels(pixmap, (addr, ctx) => handle.Free());
        }
        finally
        {
            srgb.Dispose();
            rgba.Dispose();
        }
    }
}
