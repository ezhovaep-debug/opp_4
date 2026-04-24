using System;
using System.Drawing;
using System.Windows.Forms;
using oop_4.Enums;
using oop_4.Services;
using oop_4.Storage;

namespace oop_4
{
    public partial class Form1 : Form
    {
        private FigureStorage storage;
        private FigureFactory factory;
        private EditorMode currentMode;

        public Form1()
        {
            InitializeComponent();

            storage = new FigureStorage();
            factory = new FigureFactory();
            currentMode = EditorMode.Circle;

            canvasPanel.Storage = storage;

            circleButton.Click += CircleButton_Click;
            rectangleButton.Click += RectangleButton_Click;
            squareButton.Click += SquareButton_Click;
            ellipseButton.Click += EllipseButton_Click;
            triangleButton.Click += TriangleButton_Click;
            lineButton.Click += LineButton_Click;

            colorButton.Click += ColorButton_Click;
            deleteButton.Click += DeleteButton_Click;
            clearSelectionButton.Click += ClearSelectionButton_Click;
            clearButton.Click += ClearButton_Click;

            canvasPanel.MouseDown += CanvasPanel_MouseDown;
            this.KeyDown += Form1_KeyDown;

            UpdateStatus("готово к работе");
        }

        private void CanvasPanel_MouseDown(object sender, MouseEventArgs e)
        {
            canvasPanel.Focus();

            var clickedFigures = storage.FindFiguresAt(e.Location);
            bool ctrlPressed = (ModifierKeys & Keys.Control) == Keys.Control;

            if (clickedFigures.Count > 0)
            {
                if (!ctrlPressed)
                {
                    storage.ClearSelection();

                    var topFigure = clickedFigures[clickedFigures.Count - 1];
                    topFigure.IsSelected = true;
                }
                else
                {
                    foreach (var figure in clickedFigures)
                    {
                        figure.IsSelected = !figure.IsSelected;
                    }
                }

                canvasPanel.Invalidate();
                UpdateStatus("выделение изменено");
                return;
            }

            Rectangle bounds = new Rectangle(0, 0, canvasPanel.Width, canvasPanel.Height);

            var newFigure = factory.CreateFigure(currentMode, e.Location, bounds);

            if (!ctrlPressed)
                storage.ClearSelection();

            storage.Add(newFigure);

            canvasPanel.Invalidate();

            UpdateStatus("фигура добавлена");
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                DeleteSelectedFigures();
                return;
            }

            if (e.KeyCode == Keys.Left)
            {
                MoveSelectedFigures(-10, 0);
                return;
            }

            if (e.KeyCode == Keys.Right)
            {
                MoveSelectedFigures(10, 0);
                return;
            }

            if (e.KeyCode == Keys.Up)
            {
                MoveSelectedFigures(0, -10);
                return;
            }

            if (e.KeyCode == Keys.Down)
            {
                MoveSelectedFigures(0, 10);
                return;
            }

            if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus)
            {
                ResizeSelectedFigures(10);
                return;
            }

            if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)
            {
                ResizeSelectedFigures(-10);
            }
        }

        private void MoveSelectedFigures(int dx, int dy)
        {
            var selectedFigures = storage.GetSelected();

            if (selectedFigures.Count == 0)
            {
                UpdateStatus("нет выделенных фигур для перемещения");
                return;
            }

            Rectangle bounds = new Rectangle(0, 0, canvasPanel.Width, canvasPanel.Height);

            foreach (var figure in selectedFigures)
            {
                figure.Move(dx, dy, bounds);
            }

            canvasPanel.Invalidate();
            UpdateStatus("фигуры перемещены");
        }

        private void ResizeSelectedFigures(int delta)
        {
            var selectedFigures = storage.GetSelected();

            if (selectedFigures.Count == 0)
            {
                UpdateStatus("нет выделенных фигур для изменения размера");
                return;
            }

            Rectangle bounds = new Rectangle(0, 0, canvasPanel.Width, canvasPanel.Height);

            foreach (var figure in selectedFigures)
            {
                figure.Resize(delta, bounds);
            }

            canvasPanel.Invalidate();
            UpdateStatus("размер фигур изменён");
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            var selectedFigures = storage.GetSelected();

            if (selectedFigures.Count == 0)
            {
                UpdateStatus("нет выделенных фигур для изменения цвета");
                return;
            }

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (var figure in selectedFigures)
                {
                    figure.SetColor(colorDialog.Color);
                }

                canvasPanel.Invalidate();
                UpdateStatus("цвет выделенных фигур изменён");
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            DeleteSelectedFigures();
        }

        private void ClearSelectionButton_Click(object sender, EventArgs e)
        {
            storage.ClearSelection();
            canvasPanel.Invalidate();

            UpdateStatus("выделение снято");
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            storage.Clear();
            canvasPanel.Invalidate();

            UpdateStatus("рабочая область очищена");
        }

        private void DeleteSelectedFigures()
        {
            if (storage.SelectedCount() == 0)
            {
                UpdateStatus("нет выделенных фигур для удаления");
                return;
            }

            storage.RemoveSelected();
            canvasPanel.Invalidate();

            UpdateStatus("выделенные фигуры удалены");
        }

        private void CircleButton_Click(object sender, EventArgs e)
        {
            currentMode = EditorMode.Circle;
            UpdateStatus("выбран инструмент круг");
        }

        private void RectangleButton_Click(object sender, EventArgs e)
        {
            currentMode = EditorMode.Rectangle;
            UpdateStatus("выбран инструмент прямоугольник");
        }

        private void SquareButton_Click(object sender, EventArgs e)
        {
            currentMode = EditorMode.Square;
            UpdateStatus("выбран инструмент квадрат");
        }

        private void EllipseButton_Click(object sender, EventArgs e)
        {
            currentMode = EditorMode.Ellipse;
            UpdateStatus("выбран инструмент эллипс");
        }

        private void TriangleButton_Click(object sender, EventArgs e)
        {
            currentMode = EditorMode.Triangle;
            UpdateStatus("выбран инструмент треугольник");
        }

        private void LineButton_Click(object sender, EventArgs e)
        {
            currentMode = EditorMode.Line;
            UpdateStatus("выбран инструмент линия");
        }

        private void UpdateToolButtons()
        {
            circleButton.BackColor = Color.White;
            rectangleButton.BackColor = Color.White;
            squareButton.BackColor = Color.White;
            ellipseButton.BackColor = Color.White;
            triangleButton.BackColor = Color.White;
            lineButton.BackColor = Color.White;

            Button activeButton = circleButton;

            if (currentMode == EditorMode.Rectangle)
                activeButton = rectangleButton;
            else if (currentMode == EditorMode.Square)
                activeButton = squareButton;
            else if (currentMode == EditorMode.Ellipse)
                activeButton = ellipseButton;
            else if (currentMode == EditorMode.Triangle)
                activeButton = triangleButton;
            else if (currentMode == EditorMode.Line)
                activeButton = lineButton;

            activeButton.BackColor = Color.LightPink;
        }

        private void UpdateStatus(string message)
        {
            UpdateToolButtons();

            string modeName = GetModeName();

            statusLabel.Text =
                $"Статус: {message}. Фигур: {storage.Count()}, выделено: {storage.SelectedCount()}, режим: {modeName}";
        }

        private string GetModeName()
        {
            if (currentMode == EditorMode.Circle)
                return "круг";

            if (currentMode == EditorMode.Rectangle)
                return "прямоугольник";

            if (currentMode == EditorMode.Square)
                return "квадрат";

            if (currentMode == EditorMode.Ellipse)
                return "эллипс";

            if (currentMode == EditorMode.Triangle)
                return "треугольник";

            if (currentMode == EditorMode.Line)
                return "линия";

            return "неизвестно";
        }
    }
}