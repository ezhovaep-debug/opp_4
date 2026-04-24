namespace oop_4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private oop_4.Controls.CanvasPanel canvasPanel;

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel bottomPanel;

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
        private System.Windows.Forms.Label toolsLabel;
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
            this.toolsLabel = new System.Windows.Forms.Label();
            this.propertiesLabel = new System.Windows.Forms.Label();
            this.helpLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();

            this.colorDialog = new System.Windows.Forms.ColorDialog();

            this.SuspendLayout();

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 780);
            this.MinimumSize = new System.Drawing.Size(1050, 680);
            this.Text = "Лабораторная работа 4 — визуальный редактор";
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.KeyPreview = true;

            // topPanel
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 92;
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(255, 235, 242);
            this.topPanel.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);

            // titleLabel
            this.titleLabel.Text = "Визуальный редактор фигур";
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(45, 45, 55);
            this.titleLabel.Location = new System.Drawing.Point(18, 10);

            // toolsLabel
            this.toolsLabel.Text = "Инструменты:";
            this.toolsLabel.AutoSize = true;
            this.toolsLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.toolsLabel.ForeColor = System.Drawing.Color.FromArgb(80, 80, 90);
            this.toolsLabel.Location = new System.Drawing.Point(22, 52);

            int buttonY = 48;
            int buttonW = 112;
            int buttonH = 32;
            int gap = 10;
            int startX = 130;

            this.circleButton.Text = "Круг";
            this.circleButton.SetBounds(startX, buttonY, buttonW, buttonH);

            this.rectangleButton.Text = "Прямоугольник";
            this.rectangleButton.SetBounds(startX + (buttonW + gap) * 1, buttonY, buttonW, buttonH);

            this.squareButton.Text = "Квадрат";
            this.squareButton.SetBounds(startX + (buttonW + gap) * 2, buttonY, buttonW, buttonH);

            this.ellipseButton.Text = "Эллипс";
            this.ellipseButton.SetBounds(startX + (buttonW + gap) * 3, buttonY, buttonW, buttonH);

            this.triangleButton.Text = "Треугольник";
            this.triangleButton.SetBounds(startX + (buttonW + gap) * 4, buttonY, buttonW, buttonH);

            this.lineButton.Text = "Линия";
            this.lineButton.SetBounds(startX + (buttonW + gap) * 5, buttonY, buttonW, buttonH);

            StyleToolButton(this.circleButton);
            StyleToolButton(this.rectangleButton);
            StyleToolButton(this.squareButton);
            StyleToolButton(this.ellipseButton);
            StyleToolButton(this.triangleButton);
            StyleToolButton(this.lineButton);

            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Controls.Add(this.toolsLabel);
            this.topPanel.Controls.Add(this.circleButton);
            this.topPanel.Controls.Add(this.rectangleButton);
            this.topPanel.Controls.Add(this.squareButton);
            this.topPanel.Controls.Add(this.ellipseButton);
            this.topPanel.Controls.Add(this.triangleButton);
            this.topPanel.Controls.Add(this.lineButton);

            // rightPanel
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.rightPanel.Width = 250;
            this.rightPanel.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
            this.rightPanel.Padding = new System.Windows.Forms.Padding(18);

            // propertiesLabel
            this.propertiesLabel.Text = "Панель действий";
            this.propertiesLabel.AutoSize = true;
            this.propertiesLabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.propertiesLabel.ForeColor = System.Drawing.Color.FromArgb(45, 45, 55);
            this.propertiesLabel.Location = new System.Drawing.Point(18, 22);

            this.colorButton.Text = "Выбрать цвет";
            this.colorButton.SetBounds(18, 70, 210, 40);

            this.deleteButton.Text = "Удалить выделенные";
            this.deleteButton.SetBounds(18, 124, 210, 40);

            this.clearSelectionButton.Text = "Снять выделение";
            this.clearSelectionButton.SetBounds(18, 178, 210, 40);

            this.clearButton.Text = "Очистить всё";
            this.clearButton.SetBounds(18, 232, 210, 40);

            StyleActionButton(this.colorButton);
            StyleActionButton(this.deleteButton);
            StyleActionButton(this.clearSelectionButton);
            StyleActionButton(this.clearButton);

            this.helpLabel.Text =
                "Управление\n\n" +
                "ЛКМ по пустому месту —\nсоздать фигуру\n\n" +
                "ЛКМ по фигуре —\nвыделить объект\n\n" +
                "Ctrl + ЛКМ —\nвыделить несколько\n\n" +
                "Delete — удалить\n" +
                "Стрелки — перемещение\n" +
                "+ / - — изменить размер";
            this.helpLabel.AutoSize = false;
            this.helpLabel.SetBounds(20, 315, 210, 330);
            this.helpLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.helpLabel.ForeColor = System.Drawing.Color.FromArgb(60, 60, 70);

            this.rightPanel.Controls.Add(this.propertiesLabel);
            this.rightPanel.Controls.Add(this.colorButton);
            this.rightPanel.Controls.Add(this.deleteButton);
            this.rightPanel.Controls.Add(this.clearSelectionButton);
            this.rightPanel.Controls.Add(this.clearButton);
            this.rightPanel.Controls.Add(this.helpLabel);

            // bottomPanel
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Height = 42;
            this.bottomPanel.BackColor = System.Drawing.Color.White;
            this.bottomPanel.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);

            this.statusLabel.Text = "Статус: приложение запущено";
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(55, 55, 65);
            this.statusLabel.Location = new System.Drawing.Point(14, 11);

            this.bottomPanel.Controls.Add(this.statusLabel);

            // canvasPanel
            this.canvasPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasPanel.BackColor = System.Drawing.Color.White;
            this.canvasPanel.Margin = new System.Windows.Forms.Padding(16);

            this.Controls.Add(this.canvasPanel);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.bottomPanel);
            this.Controls.Add(this.topPanel);

            this.ResumeLayout(false);
        }

        private void StyleToolButton(System.Windows.Forms.Button button)
        {
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(210, 175, 190);
            button.BackColor = System.Drawing.Color.White;
            button.ForeColor = System.Drawing.Color.FromArgb(45, 45, 55);
            button.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        }

        private void StyleActionButton(System.Windows.Forms.Button button)
        {
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(210, 175, 190);
            button.BackColor = System.Drawing.Color.White;
            button.ForeColor = System.Drawing.Color.FromArgb(45, 45, 55);
            button.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        }
    }
}