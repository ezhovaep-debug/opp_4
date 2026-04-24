using System.Drawing;
using oop_4.Enums;
using oop_4.Models;

namespace oop_4.Services
{
    public class FigureFactory
    {
        public FigureBase CreateFigure(EditorMode mode, Point centerPoint, Rectangle bounds)
        {
            FigureBase figure;

            if (mode == EditorMode.Circle)
            {
                figure = new CircleFigure(0, 0, 80);
            }
            else if (mode == EditorMode.Rectangle)
            {
                figure = new RectangleFigure(0, 0, 120, 70);
            }
            else if (mode == EditorMode.Square)
            {
                figure = new SquareFigure(0, 0, 80);
            }
            else if (mode == EditorMode.Ellipse)
            {
                figure = new EllipseFigure(0, 0, 130, 80);
            }
            else if (mode == EditorMode.Triangle)
            {
                figure = new TriangleFigure(0, 0, 110, 90);
            }
            else if (mode == EditorMode.Line)
            {
                figure = new LineFigure(0, 0, 120, 70);
            }
            else
            {
                figure = new CircleFigure(0, 0, 80);
            }

            int newX = centerPoint.X - figure.Width / 2;
            int newY = centerPoint.Y - figure.Height / 2;

            if (newX < bounds.Left)
                newX = bounds.Left;

            if (newY < bounds.Top)
                newY = bounds.Top;

            if (newX + figure.Width > bounds.Right)
                newX = bounds.Right - figure.Width;

            if (newY + figure.Height > bounds.Bottom)
                newY = bounds.Bottom - figure.Height;

            if (mode == EditorMode.Circle)
                return new CircleFigure(newX, newY, 80);

            if (mode == EditorMode.Rectangle)
                return new RectangleFigure(newX, newY, 120, 70);

            if (mode == EditorMode.Square)
                return new SquareFigure(newX, newY, 80);

            if (mode == EditorMode.Ellipse)
                return new EllipseFigure(newX, newY, 130, 80);

            if (mode == EditorMode.Triangle)
                return new TriangleFigure(newX, newY, 110, 90);

            if (mode == EditorMode.Line)
                return new LineFigure(newX, newY, 120, 70);

            return new CircleFigure(newX, newY, 80);
        }
    }
}