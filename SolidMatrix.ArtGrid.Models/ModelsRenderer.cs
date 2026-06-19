using NetVips;
using SkiaSharp;
using SolidMatrix.ArtGrid.Common;
using System.Diagnostics;
using System.Text.Json;
using VipsImage = NetVips.Image;

namespace SolidMatrix.ArtGrid.Models;

public static class ModelsRenderer
{
    // ── Layout loading ──────────────────────────────────────────────────

    public static async Task<ModelsLayout[]> LoadLayoutsAsync(string dirPath)
    {
        var layouts = new List<ModelsLayout>();

        var jsonPaths = Directory.GetFiles(dirPath, "*.json");

        foreach (var jsonPath in jsonPaths)
        {
            try
            {
                var json = await File.ReadAllTextAsync(jsonPath);

                var layout = JsonSerializer.Deserialize(json, ModelsLayoutJsonContext.Default.ModelsLayout);
                if (layout == null) continue;

                if (layout.ModelTexturePath == null) continue;
                var modelTexture = LoadImageFromDisk(Path.Combine(dirPath, layout.ModelTexturePath));
                if (modelTexture == null) continue;
                layout.ModelTexture = modelTexture;

                if (layout.ModelCoverPath == null) continue;
                var modelCover = LoadImageFromDisk(Path.Combine(dirPath, layout.ModelCoverPath));
                if (modelCover == null) continue;
                layout.ModelCover = modelCover;

                layouts.Add(layout);
            }
            catch (Exception ex)
            {
                Debug.Print(ex.Message);
                continue;
            }
        }

        return [.. layouts];
    }

    // ── Pattern image loading ───────────────────────────────────────────

    public static SKImage? LoadPatternImage(string path, out float resolution)
    {
        resolution = default;

        try
        {
            var vipsImage = VipsImage.NewFromFile(path, access: Enums.Access.Sequential);
            using var rotated = vipsImage.Autorot();

            resolution = (float)(rotated.Xres * 25.4);

            // Resize to fit within max dimension
            var options = ModelsOptions.Default;
            double scale = 1.0;
            if (rotated.Width > options.MaxPatternDimension || rotated.Height > options.MaxPatternDimension)
            {
                scale = Math.Min(1.0, (double)options.MaxPatternDimension / Math.Max(rotated.Width, rotated.Height));
            }

            VipsImage finalImage;
            if (scale < 1.0)
            {
                finalImage = rotated.Resize(scale);
            }
            else
            {
                finalImage = rotated.Copy();
            }

            resolution *= (float)scale;

            using (finalImage)
            {
                return CreateImageFromVips(finalImage);
            }
        }
        catch (Exception ex)
        {
            Debug.Print(ex.Message);
            return null;
        }
    }

    // ── Main render entry point ─────────────────────────────────────────

    public static void Render(SKCanvas canvas, float width, float height, ModelsLayout layout, ModelsRenderValue value)
    {
        canvas.Save();
        canvas.Uniform(width, height, layout.Width, layout.Height);
        canvas.ClipRect(new SKRect(0, 0, layout.Width, layout.Height));
        canvas.Clear(SKColors.White);

        if (value.Pattern == null)
        {
            RenderModelTextureCover(canvas, layout);
        }
        else
        {
            switch (value.RepeatMode)
            {
                case PatternRepeatMode.Tile:
                    RenderTile(canvas, layout, value);
                    break;
                case PatternRepeatMode.Link:
                    RenderLink(canvas, layout, value);
                    break;
                case PatternRepeatMode.Border:
                    // TODO: implement dedicated Border render
                    RenderTile(canvas, layout, value);
                    break;
                case PatternRepeatMode.Single:
                    // TODO: implement dedicated Single render
                    RenderTile(canvas, layout, value);
                    break;
            }
        }

        // Label overlay (bottom-right corner)
        if (value.Label != null)
        {
            var options = ModelsOptions.Default;
            using var font = new SKFont(options.TextTypeface, layout.FontSize);
            using var textPaint = new SKPaint
            {
                Color = SKColors.White,
                IsAntialias = true,
            };

            float padding = layout.FontSize / 4f;

            using var bgPaint = new SKPaint { Color = SKColors.Black };

            var textWidth = font.MeasureText(value.Label);
            var metrics = font.Metrics;
            float textHeight = metrics.Descent - metrics.Ascent;

            float labelW = textWidth + 2 * padding;
            float labelH = textHeight + 2 * padding;
            canvas.DrawRect(
                new SKRect(layout.Width - labelW, layout.Height - labelH, layout.Width, layout.Height),
                bgPaint);

            canvas.DrawText(
                value.Label,
                layout.Width - labelW + padding,
                layout.Height - labelH + padding - metrics.Ascent,
                SKTextAlign.Left, font, textPaint);
        }

        canvas.Restore();
    }

    // ── Private helpers ─────────────────────────────────────────────────

    private static void RenderModelTextureCover(SKCanvas canvas, ModelsLayout layout)
    {
        using var texturePaint = new SKPaint
        {
            BlendMode = SKBlendMode.Multiply,
        };
        using var coverPaint = new SKPaint();

        canvas.DrawImage(layout.ModelTexture, layout.ModelRect, texturePaint);
        canvas.DrawImage(layout.ModelCover, layout.ModelRect, coverPaint);
    }

    private static (SKMatrix modelMatrix, SKMatrix colorMatrix) CalculateMatrix(ModelsRenderValue value)
    {
        if (value.Pattern == null) return default;

        var rotateMatrix = value.Rotation switch
        {
            PatternRotation.Rotate90  => SKMatrix.CreateRotationDegrees(90),
            PatternRotation.Rotate180 => SKMatrix.CreateRotationDegrees(180),
            PatternRotation.Rotate270 => SKMatrix.CreateRotationDegrees(270),
            _ => SKMatrix.CreateRotationDegrees(0),
        };

        var modelScaleMatrix = SKMatrix.CreateScale(value.ModelScale, value.ModelScale);
        var modelTransMatrix = SKMatrix.CreateTranslation(
            -value.ModelTransX * value.Pattern.Width * value.ModelScale,
            -value.ModelTransY * value.Pattern.Height * value.ModelScale);

        var modelMatrix = SKMatrix.Identity;
        modelMatrix = SKMatrix.Concat(modelMatrix, modelTransMatrix);
        modelMatrix = SKMatrix.Concat(modelMatrix, rotateMatrix);
        modelMatrix = SKMatrix.Concat(modelMatrix, modelScaleMatrix);

        var colorScaleMatrix = SKMatrix.CreateScale(value.ColorScale, value.ColorScale);
        var colorTransMatrix = SKMatrix.CreateTranslation(
            -value.ColorTransX * value.Pattern.Width * value.ColorScale,
            -value.ColorTransY * value.Pattern.Height * value.ColorScale);

        var colorMatrix = SKMatrix.Identity;
        colorMatrix = SKMatrix.Concat(colorMatrix, colorTransMatrix);
        colorMatrix = SKMatrix.Concat(colorMatrix, rotateMatrix);
        colorMatrix = SKMatrix.Concat(colorMatrix, colorScaleMatrix);

        return (modelMatrix, colorMatrix);
    }

    private static void RenderTile(SKCanvas canvas, ModelsLayout layout, ModelsRenderValue value)
    {
        if (value.Pattern == null) return;

        (var modelMatrix, var colorMatrix) = CalculateMatrix(value);

        using var shader = SKShader.CreateImage(value.Pattern, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);

        // Model region
        {
            using var modelShader = shader.WithLocalMatrix(modelMatrix);
            using var paint = new SKPaint
            {
                Shader = modelShader,
                            };
            canvas.DrawRect(layout.ModelRect, paint);
            RenderModelTextureCover(canvas, layout);
        }

        // Color region
        {
            using var colorShader = shader.WithLocalMatrix(colorMatrix);
            using var paint = new SKPaint
            {
                Shader = colorShader,
                            };
            canvas.DrawRect(layout.ColorRect, paint);
        }
    }

    private static void RenderLink(SKCanvas canvas, ModelsLayout layout, ModelsRenderValue value)
    {
        if (value.Pattern == null) return;

        (var modelMatrix, var colorMatrix) = CalculateMatrix(value);

        // Build a "drop-half" picture tile: 2×W × H with three copies
        using var recorder = new SKPictureRecorder();
        using (var unitCanvas = recorder.BeginRecording(new SKRect(0, 0, value.Pattern.Width * 2, value.Pattern.Height)))
        {
            unitCanvas.DrawImage(value.Pattern, 0, 0);
            unitCanvas.DrawImage(value.Pattern, value.Pattern.Width, -value.Pattern.Height / 2);
            unitCanvas.DrawImage(value.Pattern, value.Pattern.Width, value.Pattern.Height / 2);
        }
        using var picture = recorder.EndRecording();
        using var shader = SKShader.CreatePicture(picture, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);

        // Model region
        {
            using var modelShader = shader.WithLocalMatrix(modelMatrix);
            using var paint = new SKPaint
            {
                Shader = modelShader,
                            };
            canvas.DrawRect(layout.ModelRect, paint);
            RenderModelTextureCover(canvas, layout);
        }

        // Color region
        {
            using var colorShader = shader.WithLocalMatrix(colorMatrix);
            using var paint = new SKPaint
            {
                Shader = colorShader,
                            };
            canvas.DrawRect(layout.ColorRect, paint);
        }
    }

    // ── Image loading helpers (NetVips → SKImage) ───────────────────────

    private static SKImage? LoadImageFromDisk(string path)
    {
        try
        {
            using var vipsImage = VipsImage.NewFromFile(path, access: Enums.Access.Random);
            using var rotated = vipsImage.Autorot();
            return CreateImageFromVips(rotated);
        }
        catch (Exception ex)
        {
            Debug.Print(ex.Message);
            return null;
        }
    }

    private static SKImage CreateImageFromVips(VipsImage image)
    {
        var srgb = image.Colourspace(Enums.Interpretation.Srgb);
        var rgba = srgb.AddAlpha();

        try
        {
            var pixels = rgba.WriteToMemory<byte>();
            var info = new SKImageInfo(rgba.Width, rgba.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
            var handle = System.Runtime.InteropServices.GCHandle.Alloc(pixels, System.Runtime.InteropServices.GCHandleType.Pinned);
            var pixmap = new SKPixmap(info, handle.AddrOfPinnedObject());
            return SKImage.FromPixels(pixmap, (_, _) => handle.Free());
        }
        finally
        {
            srgb.Dispose();
            rgba.Dispose();
        }
    }
}

// ── Extension method for Uniform scaling ────────────────────────────

public static class ModelsCanvasExtensions
{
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
}