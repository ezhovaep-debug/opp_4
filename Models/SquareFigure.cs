using System.Drawing;

namespace oop_4.Models
{
    public class SquareFigure : RectangleFigure
    {
        public SquareFigure(int x, int y, int size)
            : base(x, y, size, size)
        {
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
    }
}