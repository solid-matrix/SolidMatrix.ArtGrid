using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using SkiaSharp;

namespace SolidMatrix.ArtGrid.Common;

public class SkiaCanvas : Control
{
    public event Action<SKCanvas, double, double>? Paint;

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        context.Custom(new SkiaDrawOperation(new Rect(0, 0, Bounds.Width, Bounds.Height), Paint));
    }

    public void Invalidate() => InvalidateVisual();

    private sealed class SkiaDrawOperation : ICustomDrawOperation
    {
        private readonly Rect _bounds;
        private readonly Action<SKCanvas, double, double>? _paint;

        public SkiaDrawOperation(Rect bounds, Action<SKCanvas, double, double>? paint)
        {
            _bounds = bounds;
            _paint = paint;
        }

        public Rect Bounds => _bounds;
        public bool HitTest(Point p) => Bounds.Contains(p);
        public bool Equals(ICustomDrawOperation? other) => false;
        public void Dispose() { }

        public void Render(ImmediateDrawingContext context)
        {
            if (context.TryGetFeature<ISkiaSharpApiLeaseFeature>() is not { } leaseFeature)
                return;

            using var lease = leaseFeature.Lease();
            var canvas = lease.SkCanvas;
            canvas.Save();
            try
            {
                canvas.ClipRect(new SKRect(0, 0, (float)_bounds.Width, (float)_bounds.Height));
                _paint?.Invoke(canvas, _bounds.Width, _bounds.Height);
            }
            finally
            {
                canvas.Restore();
            }
        }
    }
}
