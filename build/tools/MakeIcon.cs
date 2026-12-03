using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

// TIA Backup icon: purple squircle + outer spin arrow + inner ring (offset left/down).
class MakeIcon {
    const float Size = 256f;

    static int Main(string[] args) {
        string outPath = args.Length > 0 ? args[0] : "app.png";
        using (var bmp = new Bitmap((int)Size, (int)Size, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bmp)) {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);

            var tile = new RectangleF(10f, 10f, Size - 20f, Size - 20f);
            using (var path = RoundRect(tile, 56f)) {
                using (var bg = new LinearGradientBrush(tile,
                    Color.FromArgb(0xB3, 0x86, 0xFF),
                    Color.FromArgb(0x5E, 0x2F, 0xC4),
                    52f)) {
                    g.FillPath(bg, path);
                }
                using (var glow = new PathGradientBrush(path)) {
                    glow.CenterPoint = new PointF(tile.X + tile.Width * 0.3f, tile.Y + tile.Height * 0.25f);
                    glow.CenterColor = Color.FromArgb(80, 255, 255, 255);
                    glow.SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) };
                    g.FillPath(glow, path);
                }
                using (var rim = new Pen(Color.FromArgb(50, 255, 255, 255), 3.5f))
                    g.DrawPath(rim, path);
            }

            var c = new PointF(Size / 2f, Size / 2f);
            // Same center/size as original; arc only under the hub (bottom), open toward the top.
            using (var pen = new Pen(Color.FromArgb(90, 255, 255, 255), 10f)) {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                // Left side, nudged a bit counter-clockwise from 115°.
                g.DrawArc(pen, c.X - 42f, c.Y - 42f, 84f, 84f, 78f, 160f);
            }

            DrawArcArrow(g, c, 72f, 24f, 30f, 300f, 32f, 40f);

            using (var br = new SolidBrush(Color.White))
                g.FillEllipse(br, c.X - 16f, c.Y - 16f, 32f, 32f);

            bmp.Save(outPath, ImageFormat.Png);
        }
        Console.WriteLine("OK " + outPath);
        return 0;
    }

    static void DrawArcArrow(Graphics g, PointF c, float r, float stroke, float start, float sweep,
        float headHalf, float headLen) {
        using (var pen = new Pen(Color.White, stroke)) {
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Flat;
            g.DrawArc(pen, c.X - r, c.Y - r, r * 2f, r * 2f, start, sweep);
        }
        double end = (start + sweep) * Math.PI / 180.0;
        var p = new PointF(c.X + r * (float)Math.Cos(end), c.Y + r * (float)Math.Sin(end));
        var tan = new PointF(-(float)Math.Sin(end), (float)Math.Cos(end));
        var n = new PointF((float)Math.Cos(end), (float)Math.Sin(end));
        var tip = new PointF(p.X + tan.X * headLen, p.Y + tan.Y * headLen);
        var a = new PointF(p.X + n.X * headHalf - tan.X * 4f, p.Y + n.Y * headHalf - tan.Y * 4f);
        var b = new PointF(p.X - n.X * headHalf - tan.X * 4f, p.Y - n.Y * headHalf - tan.Y * 4f);
        using (var path = new GraphicsPath()) {
            path.AddPolygon(new[] { tip, a, b });
            using (var br = new SolidBrush(Color.White)) g.FillPath(br, path);
            using (var round = new Pen(Color.White, 7f) { LineJoin = LineJoin.Round }) g.DrawPath(round, path);
        }
    }

    static GraphicsPath RoundRect(RectangleF r, float radius) {
        float d = radius * 2f;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
