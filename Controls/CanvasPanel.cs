using System.Drawing;
using System.Windows.Forms;
using oop_4.Storage;

namespace oop_4.Controls
{
    public class CanvasPanel : Panel
    {
        public FigureStorage Storage { get; set; }

        public CanvasPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (Storage == null)
                return;

            foreach (var figure in Storage.GetAll())
            {
                figure.Draw(e.Graphics);
            }
        }
    }
}