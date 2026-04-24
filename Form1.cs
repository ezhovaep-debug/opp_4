using System;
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
            currentMode = EditorMode.Select;

            canvasPanel.Storage = storage;

            selectButton.Click += SelectButton_Click;
            circleButton.Click += CircleButton_Click;
            rectangleButton.Click += RectangleButton_Click;
            squareButton.Click += SquareButton_Click;
            ellipseButton.Click += EllipseButton_Click;
            triangleButton.Click += TriangleButton_Click;
            lineButton.Click += LineButton_Click;

            UpdateStatus("готово к работе");
        }

        private void SelectButton_Click(object sender, EventArgs e)
        {
            currentMode = EditorMode.Select;
            UpdateStatus("выбран режим выбора");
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

        private void UpdateStatus(string message)
        {
            string modeName = GetModeName();

            statusLabel.Text =
                $"Статус: {message}. Фигур: {storage.Count()}, выделено: {storage.SelectedCount()}, режим: {modeName}";
        }

        private string GetModeName()
        {
            if (currentMode == EditorMode.Select)
                return "выбор";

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