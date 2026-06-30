using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Controls
{
    public class SplashDrawable : IDrawable
    {
        // ── Animation state ───────────────────────────────────────────────
        public double ForwardAngle { get; set; }
        public double ReverseAngle { get; set; }
        public PointF Centre { get; set; } = new(50, 50);

        // ── Theme colors ──────────────────────────────────────────────────
        public Color AccentColor { get; set; } = Color.FromArgb("#FF00BFFF");
        public Color BorderColor { get; set; } = Color.FromArgb("#9900BFFF");

        // ── Geometry constants ────────────────────────────────────────────
        private const float OuterR = 55f;
        private const float MidR = 43f;
        private const float ArcStroke = 3f;
        private const float ArcStroke2 = 1.5f;
        private const float ArcSweep = 270f;   // ← wider tail (was 90°)
        private const float ArcSweep2 = 330f;    // ← wider counter tail (was 30°)

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.Antialias = true;

            float cx = Centre.X;
            float cy = Centre.Y;

            // ── Ambient radial glow ───────────────────────────────────────
            var glowPaint = new RadialGradientPaint
            {
                Center = new Point(0.5, 0.5),
                Radius = 0.5f,
                GradientStops =
                [
                    new PaintGradientStop(0f, Color.FromRgba(
                    AccentColor.Red, AccentColor.Green, AccentColor.Blue, 0.05f)),
                new PaintGradientStop(1f, Colors.Transparent)
                ]
            };
            canvas.SetFillPaint(glowPaint, new RectF(cx - 150, cy - 150, 300, 300));
            canvas.FillCircle(cx, cy, 150);

            // ── Static outer ring ─────────────────────────────────────────
            canvas.StrokeColor = BorderColor;
            canvas.StrokeSize = 2f;
            canvas.DrawCircle(cx, cy, OuterR);

            // ── Static mid ring ───────────────────────────────────────────
            canvas.StrokeColor = Color.FromRgba(
                BorderColor.Red, BorderColor.Green, BorderColor.Blue, 0.4f);
            canvas.StrokeSize = 1f;
            canvas.DrawCircle(cx, cy, MidR);

            // ── Forward spinning arc ──────────────────────────────────────
            DrawArc(canvas, cx, cy,
                radius: OuterR,
                startDeg: (float)ForwardAngle,
                sweepDeg: ArcSweep,
                color: AccentColor,
                stroke: ArcStroke,
                opacity: 1f,
                glow: true);

            // ── Counter-spinning arc ──────────────────────────────────────
            DrawArc(canvas, cx, cy,
                radius: MidR - 2,
                startDeg: (float)ReverseAngle,
                sweepDeg: ArcSweep2,
                color: AccentColor,
                stroke: ArcStroke2,
                opacity: 0.45f,
                glow: false);

            // ── Inner hex mark ────────────────────────────────────────────
            DrawHex(canvas, cx, cy, outerRadius: 18f, innerRadius: 12f);
        }

        // ── Arc helper ────────────────────────────────────────────────────

        private static void DrawArc(ICanvas canvas, float cx, float cy, float radius,
            float startDeg, float sweepDeg, Color color,
            float stroke, float opacity, bool glow)
        {
            float left = cx - radius;
            float top = cy - radius;
            float size = radius * 2;

            float endDeg = startDeg + sweepDeg;

            if (glow)
            {
                // Wide soft glow pass
                canvas.StrokeColor = Color.FromRgba(color.Red, color.Green, color.Blue, 0.28f * opacity);
                canvas.StrokeSize = stroke + 8f;
                canvas.StrokeLineCap = LineCap.Round;
                canvas.DrawArc(left, top, size, size, -startDeg, -endDeg, false, false);

                // Medium glow pass
                canvas.StrokeColor = Color.FromRgba(color.Red, color.Green, color.Blue, 0.45f * opacity);
                canvas.StrokeSize = stroke + 3f;
                canvas.DrawArc(left, top, size, size, -startDeg, -endDeg, false, false);
            }

            // Crisp arc on top
            canvas.StrokeColor = Color.FromRgba(color.Red, color.Green, color.Blue, opacity);
            canvas.StrokeSize = stroke;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawArc(left, top, size, size, -startDeg, -endDeg, false, false);
        }

        // ── Hex mark helper ───────────────────────────────────────────────

        private void DrawHex(ICanvas canvas, float cx, float cy,
                             float outerRadius, float innerRadius)
        {
            var outerPath = HexPath(cx, cy, outerRadius);
            canvas.StrokeColor = AccentColor;
            canvas.StrokeSize = 1.5f;
            canvas.FillColor = Colors.Transparent;
            canvas.DrawPath(outerPath);

            var innerPath = HexPath(cx, cy, innerRadius);
            canvas.FillColor = Color.FromRgba(
                AccentColor.Red, AccentColor.Green, AccentColor.Blue, 0.2f);
            canvas.FillPath(innerPath);
        }

        private static PathF HexPath(float cx, float cy, float r)
        {
            var path = new PathF();
            for (int i = 0; i < 6; i++)
            {
                double angle = Math.PI / 180.0 * (60 * i - 90);
                float x = cx + r * (float)Math.Cos(angle);
                float y = cy + r * (float)Math.Sin(angle);
                if (i == 0) path.MoveTo(x, y);
                else path.LineTo(x, y);
            }
            path.Close();
            return path;
        }
    }
}
