using System;
using System.Drawing;

namespace oop_4.Models
{
    public class TriangleFigure : FigureBase
    {
        public TriangleFigure(int x, int y, int width, int height)
            : base(x, y, width, height)
        {
        }

        public override void Draw(Graphics g)
        {
            Point p1 = new Point(x + width / 2, y);
            Point p2 = new Point(x, y + height);
            Point p3 = new Point(x + width, y + height);

            Point[] points = { p1, p2, p3 };

            using (SolidBrush brush = new SolidBrush(FillColor))
            using (Pen pen = GetBorderPen())
            {
                g.FillPolygon(brush, points);
                g.DrawPolygon(pen, points);
            }
        }

        public override bool ContainsPoint(Point point)
        {
            Point p1 = new Point(x + width / 2, y);
            Point p2 = new Point(x, y + height);
            Point p3 = new Point(x + width, y + height);

            double fullArea = GetTriangleArea(p1, p2, p3);
            double area1 = GetTriangleArea(point, p2, p3);
            double area2 = GetTriangleArea(p1, point, p3);
            double area3 = GetTriangleArea(p1, p2, point);

            return Math.Abs(fullArea - (area1 + area2 + area3)) < 0.5;
        }

        private double GetTriangleArea(Point a, Point b, Point c)
        {
            return Math.Abs(
                (a.X * (b.Y - c.Y) +
                 b.X * (c.Y - a.Y) +
                 c.X * (a.Y - b.Y)) / 2.0
            );
        }
    }
}