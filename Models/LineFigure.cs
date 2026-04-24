using System;
using System.Drawing;

namespace oop_4.Models
{
    public class LineFigure : FigureBase
    {
        public LineFigure(int x, int y, int width, int height)
            : base(x, y, width, height)
        {
        }

        public override void Draw(Graphics g)
        {
            using (Pen pen = GetBorderPen())
            {
                pen.Color = FillColor;
                g.DrawLine(pen, x, y, x + width, y + height);
            }

            if (IsSelected)
            {
                using (Pen framePen = new Pen(Color.DeepPink, 1))
                {
                    framePen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    g.DrawRectangle(framePen, x, y, width, height);
                }
            }
        }

        public override bool ContainsPoint(Point point)
        {
            double x1 = x;
            double y1 = y;
            double x2 = x + width;
            double y2 = y + height;

            double distance = Math.Abs(
                (y2 - y1) * point.X -
                (x2 - x1) * point.Y +
                x2 * y1 -
                y2 * x1
            ) / Math.Sqrt(
                Math.Pow(y2 - y1, 2) +
                Math.Pow(x2 - x1, 2)
            );

            bool insideBounds =
                point.X >= Math.Min(x1, x2) - 5 &&
                point.X <= Math.Max(x1, x2) + 5 &&
                point.Y >= Math.Min(y1, y2) - 5 &&
                point.Y <= Math.Max(y1, y2) + 5;

            return distance <= 5 && insideBounds;
        }
    }
}