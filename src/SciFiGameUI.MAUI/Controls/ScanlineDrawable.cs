using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Controls
{
    /// <summary>
    /// Draws subtle 1px horizontal scanlines across the entire surface,
    /// replicating the WPF DrawingBrush TileMode=Tile scanline effect.
    /// </summary>
    public class ScanlineDrawable : IDrawable
    {
        // Line every N pixels — matches WPF Viewport="0,0,1,4"
        private const float LineSpacing = 4f;

        // #08FFFFFF = white at ~3% opacity
        private static readonly Color LineColor = Color.FromRgba(1f, 1f, 1f, 0.031f);

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.StrokeColor = LineColor;
            canvas.StrokeSize = 1f;

            float y = 0;
            while (y < dirtyRect.Height)
            {
                canvas.DrawLine(dirtyRect.Left, y, dirtyRect.Right, y);
                y += LineSpacing;
            }
        }
    }
}
