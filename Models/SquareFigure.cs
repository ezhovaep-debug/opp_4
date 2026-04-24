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
            base.Resize(delta, bounds);

            int size = Width < Height ? Width : Height;
            width = size;
            height = size;
        }
    }
}