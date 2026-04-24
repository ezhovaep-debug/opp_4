using System.Drawing;

namespace oop_4.Models
{
    public class RectangleFigure : FigureBase
    {
        public RectangleFigure(int x, int y, int width, int height)
            : base(x, y, width, height)
        {
        }

        public override void Draw(Graphics g)
        {
            using (SolidBrush brush = new SolidBrush(FillColor))
            using (Pen pen = GetBorderPen())
            {
                g.FillRectangle(brush, x, y, width, height);
                g.DrawRectangle(pen, x, y, width, height);
            }
        }

        public override bool ContainsPoint(Point point)
        {
            return point.X >= x && point.X <= x + width &&
                   point.Y >= y && point.Y <= y + height;
        }
    }
}