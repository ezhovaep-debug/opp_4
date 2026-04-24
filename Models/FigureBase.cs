using System.Drawing;

namespace oop_4.Models
{
    public abstract class FigureBase
    {
        protected int x;
        protected int y;
        protected int width;
        protected int height;

        public bool IsSelected { get; set; }
        public Color FillColor { get; set; }

        public int X => x;
        public int Y => y;
        public int Width => width;
        public int Height => height;

        protected FigureBase(int x, int y, int width, int height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;

            IsSelected = false;
            FillColor = Color.LightPink;
        }

        public abstract void Draw(Graphics g);

        public abstract bool ContainsPoint(Point point);

        public virtual void Move(int dx, int dy, Rectangle bounds)
        {
            int newX = x + dx;
            int newY = y + dy;

            if (newX < bounds.Left)
                newX = bounds.Left;

            if (newY < bounds.Top)
                newY = bounds.Top;

            if (newX + width > bounds.Right)
                newX = bounds.Right - width;

            if (newY + height > bounds.Bottom)
                newY = bounds.Bottom - height;

            x = newX;
            y = newY;
        }

        public virtual void Resize(int delta, Rectangle bounds)
        {
            int newWidth = width + delta;
            int newHeight = height + delta;

            if (newWidth < 20)
                newWidth = 20;

            if (newHeight < 20)
                newHeight = 20;

            if (x + newWidth > bounds.Right)
                newWidth = bounds.Right - x;

            if (y + newHeight > bounds.Bottom)
                newHeight = bounds.Bottom - y;

            width = newWidth;
            height = newHeight;
        }

        protected Pen GetBorderPen()
        {
            if (IsSelected)
                return new Pen(Color.DeepPink, 3);

            return new Pen(Color.Black, 2);
        }

        public void SetColor(Color color)
        {
            FillColor = color;
        }
    }
}