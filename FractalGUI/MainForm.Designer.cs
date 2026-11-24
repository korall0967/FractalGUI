namespace FractalGUI
{
    partial class MainForm : Form
    {
        private System.ComponentModel.IContainer? components = null;

        // Элементы управления
        private TrackBar iterationsTrackBar = null!;
        private TextBox iterationsTextBox = null!;
        private Label iterationsLabel = null!;
        private TrackBar radiusTrackBar = null!;
        private TextBox radiusTextBox = null!;
        private Label radiusLabel = null!;
        private TrackBar resolutionTrackBar = null!;
        private TextBox resolutionTextBox = null!;
        private Label resolutionLabel = null!;
        private Label cReLabel = null!;
        private TextBox cReTextBox = null!;
        private Label cImLabel = null!;
        private TextBox cImTextBox = null!;
        private Label areaWidthLabel = null!;
        private TextBox areaWidthTextBox = null!;
        private Button calculateButton = null!;
        private Button resetButton = null!;
        private Button saveButton = null!;
        private PictureBox pictureBox = null!;
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel statusLabel = null!;
        private ToolStripProgressBar progressBar = null!;
        private Panel controlPanel = null!;
        private Label emptyLabel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // Настройка формы
            Text = "Множество Жюлиа: f(z) = z² + c";
            ClientSize = new Size(900, 900);
            MinimumSize = new Size(750, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 240, 240);

            // Панель управления
            controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 160,
                BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(10)
            };

            var titleLabel = new Label
            {
                Text = "Параметры фрактала",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };
            controlPanel.Controls.Add(titleLabel);

            // === Лимит итераций ===
            iterationsLabel = new Label
            {
                Text = "Лимит итераций:",
                Location = new Point(20, 45),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(iterationsLabel);

            iterationsTrackBar = new TrackBar
            {
                Location = new Point(130, 45),
                Size = new Size(300, 45),
                Minimum = 10,
                Maximum = 500,
                Value = 200,
                TickFrequency = 50,
                LargeChange = 50,
                SmallChange = 10
            };
            controlPanel.Controls.Add(iterationsTrackBar);

            iterationsTextBox = new TextBox
            {
                Location = new Point(440, 45),
                Size = new Size(60, 23),
                Text = "200",
                TextAlign = HorizontalAlignment.Center
            };
            controlPanel.Controls.Add(iterationsTextBox);

            // === Радиус выхода ===
            radiusLabel = new Label
            {
                Text = "Радиус выхода:",
                Location = new Point(20, 80),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(radiusLabel);

            radiusTrackBar = new TrackBar
            {
                Location = new Point(130, 80),
                Size = new Size(300, 45),
                Minimum = 2,
                Maximum = 10,
                Value = 2,
                TickFrequency = 1
            };
            controlPanel.Controls.Add(radiusTrackBar);

            radiusTextBox = new TextBox
            {
                Location = new Point(440, 80),
                Size = new Size(60, 23),
                Text = "2",
                TextAlign = HorizontalAlignment.Center
            };
            controlPanel.Controls.Add(radiusTextBox);

            // === Разрешение ===
            resolutionLabel = new Label
            {
                Text = "Разрешение:",
                Location = new Point(20, 115),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(resolutionLabel);

            resolutionTrackBar = new TrackBar
            {
                Location = new Point(130, 115),
                Size = new Size(300, 45),
                Minimum = 100,
                Maximum = 1200,
                Value = 800,
                TickFrequency = 100
            };
            controlPanel.Controls.Add(resolutionTrackBar);

            resolutionTextBox = new TextBox
            {
                Location = new Point(440, 115),
                Size = new Size(60, 23),
                Text = "800",
                TextAlign = HorizontalAlignment.Center
            };
            controlPanel.Controls.Add(resolutionTextBox);

            // === Параметр c = Re + i*Im ===
            cReLabel = new Label
            {
                Text = "c, Re:",
                Location = new Point(520, 45),
                Size = new Size(110, 25),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(cReLabel);

            cReTextBox = new TextBox
            {
                Location = new Point(635, 45),
                Size = new Size(60, 23),
                Text = "-0.4",
                TextAlign = HorizontalAlignment.Center
            };
            controlPanel.Controls.Add(cReTextBox);

            cImLabel = new Label
            {
                Text = "c, Im:",
                Location = new Point(520, 80),
                Size = new Size(110, 25),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(cImLabel);

            cImTextBox = new TextBox
            {
                Location = new Point(635, 80),
                Size = new Size(60, 23),
                Text = "0.6",
                TextAlign = HorizontalAlignment.Center
            };
            controlPanel.Controls.Add(cImTextBox);

            // === Размер области визуализации (ширина по оси X) ===
            areaWidthLabel = new Label
            {
                Text = "Ширина области:",
                Location = new Point(520, 115),
                Size = new Size(110, 25),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(areaWidthLabel);

            areaWidthTextBox = new TextBox
            {
                Location = new Point(635, 115),
                Size = new Size(60, 23),
                Text = "4",
                TextAlign = HorizontalAlignment.Center
            };
            controlPanel.Controls.Add(areaWidthTextBox);

            // === Кнопки ===
            calculateButton = new Button
            {
                Text = "Построить фрактал",
                Location = new Point(715, 40),
                Size = new Size(160, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            calculateButton.FlatAppearance.BorderSize = 0;
            controlPanel.Controls.Add(calculateButton);

            resetButton = new Button
            {
                Text = "Сбросить приближение",
                Location = new Point(715, 80),
                Size = new Size(160, 30),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            resetButton.FlatAppearance.BorderSize = 0;
            controlPanel.Controls.Add(resetButton);

            saveButton = new Button
            {
                Text = "Сохранить",
                Location = new Point(715, 115),
                Size = new Size(160, 30),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false,
                Cursor = Cursors.Hand
            };
            saveButton.FlatAppearance.BorderSize = 0;
            controlPanel.Controls.Add(saveButton);

            // === PictureBox для отображения фрактала ===
            // StretchImage: размер изображения подстраивается под элемент,
            // поэтому координаты мыши напрямую соотносятся с точками фрактала
            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // === Подсказка ===
            emptyLabel = new Label
            {
                Text = "Нажмите 'Построить фрактал'\nдля начала визуализации.\n\nДля приближения выделите область мышью.",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Visible = true
            };
            pictureBox.Controls.Add(emptyLabel);

            // === Статусная строка ===
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Готов к расчету");
            progressBar = new ToolStripProgressBar
            {
                Visible = false,
                Style = ProgressBarStyle.Continuous,
                Minimum = 0,
                Maximum = 100,
                Width = 150
            };
            statusStrip.Items.Add(statusLabel);
            statusStrip.Items.Add(new ToolStripSeparator());
            statusStrip.Items.Add(progressBar);

            // Добавляем все на форму (порядок важен для Dock)
            Controls.Add(pictureBox);
            Controls.Add(controlPanel);
            Controls.Add(statusStrip);

            AutoScaleMode = AutoScaleMode.Font;
            AutoScaleDimensions = new SizeF(7F, 15F);
        }
    }
}