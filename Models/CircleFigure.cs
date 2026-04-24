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

        public override void Resize(int delta, Rectangle bounds)
        {
            int newSize = Width + delta;

            if (newSize < 20)
                newSize = 20;

            if (X + newSize > bounds.Right || Y + newSize > bounds.Bottom)
                return;

            width = newSize;
            height = newSize;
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