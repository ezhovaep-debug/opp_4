using System.Drawing;

namespace oop_4.Models
{
    public class EllipseFigure : FigureBase
    {
        public EllipseFigure(int x, int y, int width, int height)
            : base(x, y, width, height)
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

            double radiusX = width / 2.0;
            double radiusY = height / 2.0;

            if (radiusX <= 0 || radiusY <= 0)
                return false;

            double dx = (point.X - centerX) / radiusX;
            double dy = (point.Y - centerY) / radiusY;

            return dx * dx + dy * dy <= 1;
        }
    }
}