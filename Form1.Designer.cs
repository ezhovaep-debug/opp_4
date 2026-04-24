namespace oop_4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private oop_4.Controls.CanvasPanel canvasPanel;

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel bottomPanel;

        private System.Windows.Forms.Button selectButton;
        private System.Windows.Forms.Button circleButton;
        private System.Windows.Forms.Button rectangleButton;
        private System.Windows.Forms.Button squareButton;
        private System.Windows.Forms.Button ellipseButton;
        private System.Windows.Forms.Button triangleButton;
        private System.Windows.Forms.Button lineButton;

        private System.Windows.Forms.Button colorButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button clearSelectionButton;
        private System.Windows.Forms.Button clearButton;

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label propertiesLabel;
        private System.Windows.Forms.Label helpLabel;
        private System.Windows.Forms.Label statusLabel;

        private System.Windows.Forms.ColorDialog colorDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.canvasPanel = new oop_4.Controls.CanvasPanel();

            this.topPanel = new System.Windows.Forms.Panel();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.bottomPanel = new System.Windows.Forms.Panel();

            this.selectButton = new System.Windows.Forms.Button();
            this.circleButton = new System.Windows.Forms.Button();
            this.rectangleButton = new System.Windows.Forms.Button();
            this.squareButton = new System.Windows.Forms.Button();
            this.ellipseButton = new System.Windows.Forms.Button();
            this.triangleButton = new System.Windows.Forms.Button();
            this.lineButton = new System.Windows.Forms.Button();

            this.colorButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.clearSelectionButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();

            this.titleLabel = new System.Windows.Forms.Label();
            this.propertiesLabel = new System.Windows.Forms.Label();
            this.helpLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();

            this.colorDialog = new System.Windows.Forms.ColorDialog();

            this.SuspendLayout();

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 760);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Text = "Лабораторная работа 4 — визуальный редактор";
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.KeyPreview = true;

            // topPanel
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 76;
            this.topPanel.BackColor = System.Drawing.Color.MistyRose;
            this.topPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);

            // titleLabel
            this.titleLabel.Text = "Визуальный редактор фигур";
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(14, 12);

            // buttons top
            int buttonY = 40;
            int buttonW = 105;
            int buttonH = 28;
            int gap = 8;
            int startX = 14;

            this.selectButton.Text = "Выбор";
            this.selectButton.SetBounds(startX, buttonY, buttonW, buttonH);

            this.circleButton.Text = "Круг";
            this.circleButton.SetBounds(startX + (buttonW + gap) * 1, buttonY, buttonW, buttonH);

            this.rectangleButton.Text = "Прямоуг.";
            this.rectangleButton.SetBounds(startX + (buttonW + gap) * 2, buttonY, buttonW, buttonH);

            this.squareButton.Text = "Квадрат";
            this.squareButton.SetBounds(startX + (buttonW + gap) * 3, buttonY, buttonW, buttonH);

            this.ellipseButton.Text = "Эллипс";
            this.ellipseButton.SetBounds(startX + (buttonW + gap) * 4, buttonY, buttonW, buttonH);

            this.triangleButton.Text = "Треугольник";
            this.triangleButton.SetBounds(startX + (buttonW + gap) * 5, buttonY, buttonW, buttonH);

            this.lineButton.Text = "Линия";
            this.lineButton.SetBounds(startX + (buttonW + gap) * 6, buttonY, buttonW, buttonH);

            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Controls.Add(this.selectButton);
            this.topPanel.Controls.Add(this.circleButton);
            this.topPanel.Controls.Add(this.rectangleButton);
            this.topPanel.Controls.Add(this.squareButton);
            this.topPanel.Controls.Add(this.ellipseButton);
            this.topPanel.Controls.Add(this.triangleButton);
            this.topPanel.Controls.Add(this.lineButton);

            // rightPanel
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.rightPanel.Width = 230;
            this.rightPanel.BackColor = System.Drawing.Color.White;
            this.rightPanel.Padding = new System.Windows.Forms.Padding(12);

            // propertiesLabel
            this.propertiesLabel.Text = "Свойства и действия";
            this.propertiesLabel.AutoSize = true;
            this.propertiesLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.propertiesLabel.Location = new System.Drawing.Point(14, 18);

            this.colorButton.Text = "Выбрать цвет";
            this.colorButton.SetBounds(14, 60, 190, 36);

            this.deleteButton.Text = "Удалить выделенные";
            this.deleteButton.SetBounds(14, 108, 190, 36);

            this.clearSelectionButton.Text = "Снять выделение";
            this.clearSelectionButton.SetBounds(14, 156, 190, 36);

            this.clearButton.Text = "Очистить всё";
            this.clearButton.SetBounds(14, 204, 190, 36);

            this.helpLabel.Text =
                "Управление:\n\n" +
                "ЛКМ — создать или выбрать\n" +
                "Ctrl + ЛКМ — несколько фигур\n" +
                "Delete — удалить\n" +
                "Стрелки — перемещение\n" +
                "+ / - — размер";
            this.helpLabel.AutoSize = false;
            this.helpLabel.SetBounds(14, 270, 195, 230);
            this.helpLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            this.rightPanel.Controls.Add(this.propertiesLabel);
            this.rightPanel.Controls.Add(this.colorButton);
            this.rightPanel.Controls.Add(this.deleteButton);
            this.rightPanel.Controls.Add(this.clearSelectionButton);
            this.rightPanel.Controls.Add(this.clearButton);
            this.rightPanel.Controls.Add(this.helpLabel);

            // bottomPanel
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Height = 38;
            this.bottomPanel.BackColor = System.Drawing.Color.White;
            this.bottomPanel.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);

            this.statusLabel.Text = "Статус: приложение запущено";
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.statusLabel.Location = new System.Drawing.Point(12, 10);

            this.bottomPanel.Controls.Add(this.statusLabel);

            // canvasPanel
            this.canvasPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasPanel.Margin = new System.Windows.Forms.Padding(12);
            this.canvasPanel.BackColor = System.Drawing.Color.White;

            // add controls
            this.Controls.Add(this.canvasPanel);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.bottomPanel);
            this.Controls.Add(this.topPanel);

            this.ResumeLayout(false);
        }
    }
}