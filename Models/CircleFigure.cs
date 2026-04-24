using System;
using System.Drawing;

namespace oop_4.Models
{
    public class CircleFigure : FigureBase
    {
        public CircleFigure(int x, int y, int size)
            : base(x, y, size, size)
        {
        }

        public override void Draw(Graphics g)
        {
            using (SolidBrush brush = new SolidBrush(FillColor))
            using (Pen pen = GetBorderPen())
            {
                g.FillEllipse(brush, x, y, width, height);
                g.DrawEllipse(pen, x, y, width, height);
            }
        }

        public override bool ContainsPoint(Point point)
        {
            double centerX = x + width / 2.0;
            double centerY = y + height / 2.0;
            double radius = width / 2.0;

            double dx = point.X - centerX;
            double dy = point.Y - centerY;

            return dx * dx + dy * dy <= radius * radius;
        }
    }
}