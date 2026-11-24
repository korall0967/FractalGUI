using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using FractalLibrary;

namespace FractalGUI
{
    /// <summary>
    /// Главная форма: только взаимодействие с библиотекой FractalLibrary
    /// </summary>
    public partial class MainForm : Form
    {
        // Параметры текущей области просмотра (комплексная плоскость)
        private const double DefaultCenterX = 0;
        private const double DefaultCenterY = 0;
        private const double DefaultWidth = 4;

        private double _centerX = DefaultCenterX;
        private double _centerY = DefaultCenterY;
        private double _width = DefaultWidth;

        // Состояние выделения области мышью
        private bool _selecting;
        private Point _selectionStart;
        private Rectangle _selection;

        private bool _busy;

        public MainForm()
        {
            InitializeComponent();
            InitializeEvents();
            UpdateEmptyLabelVisibility();
        }

        private void InitializeEvents()
        {
            // Связывание TrackBar и TextBox для итераций
            iterationsTrackBar.Scroll += (s, e) =>
                iterationsTextBox.Text = iterationsTrackBar.Value.ToString();
            iterationsTextBox.TextChanged += (s, e) =>
            {
                if (int.TryParse(iterationsTextBox.Text, out int value))
                {
                    value = Math.Clamp(value, iterationsTrackBar.Minimum, iterationsTrackBar.Maximum);
                    iterationsTrackBar.Value = value;
                    iterationsTextBox.Text = value.ToString();
                }
            };

            // Связывание TrackBar и TextBox для радиуса выхода
            radiusTrackBar.Scroll += (s, e) =>
                radiusTextBox.Text = radiusTrackBar.Value.ToString();
            radiusTextBox.TextChanged += (s, e) =>
            {
                if (int.TryParse(radiusTextBox.Text, out int value))
                {
                    value = Math.Clamp(value, radiusTrackBar.Minimum, radiusTrackBar.Maximum);
                    radiusTrackBar.Value = value;
                    radiusTextBox.Text = value.ToString();
                }
            };

            // Связывание TrackBar и TextBox для разрешения
            resolutionTrackBar.Scroll += (s, e) =>
                resolutionTextBox.Text = resolutionTrackBar.Value.ToString();
            resolutionTextBox.TextChanged += (s, e) =>
            {
                if (int.TryParse(resolutionTextBox.Text, out int value))
                {
                    value = Math.Clamp(value, resolutionTrackBar.Minimum, resolutionTrackBar.Maximum);
                    resolutionTrackBar.Value = value;
                    resolutionTextBox.Text = value.ToString();
                }
            };

            // Кнопки
            calculateButton.Click += async (s, e) =>
            {
                // Размер области берем из поля ввода
                if (TryParseDouble(areaWidthTextBox.Text, out var w) && w > 0)
                    _width = w;
                await BuildFractalAsync();
            };
            resetButton.Click += async (s, e) =>
            {
                ResetView();
                await BuildFractalAsync();
            };
            saveButton.Click += SaveButton_Click;

            // Выделение области для приближения
            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
            pictureBox.Paint += PictureBox_Paint;
        }

        private void UpdateEmptyLabelVisibility()
        {
            emptyLabel.Visible = (pictureBox.Image == null);
            emptyLabel.BringToFront();
        }

        /// <summary>Сброс приближения к исходной области</summary>
        private void ResetView()
        {
            _centerX = DefaultCenterX;
            _centerY = DefaultCenterY;
            _width = DefaultWidth;
            areaWidthTextBox.Text = DefaultWidth.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Разбор вещественного числа, допускается и точка, и запятая</summary>
        private static bool TryParseDouble(string text, out double value)
            => double.TryParse(text.Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out value);

        private void SetBusy(bool busy)
        {
            _busy = busy;
            calculateButton.Enabled = !busy;
            resetButton.Enabled = !busy;
            progressBar.Value = 0;
            progressBar.Visible = busy;
        }

        /// <summary>
        /// Расчет и отображение фрактала для текущей области просмотра
        /// </summary>
        private async Task BuildFractalAsync()
        {
            if (_busy) return;

            if (!TryParseDouble(cReTextBox.Text, out var cRe) ||
                !TryParseDouble(cImTextBox.Text, out var cIm))
            {
                MessageBox.Show("Параметр c задан неверно.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetBusy(true);
            statusLabel.Text = "Расчет фрактала...";

            try
            {
                // Параметры
                int iterations = iterationsTrackBar.Value;
                double radius = radiusTrackBar.Value;
                int columns = resolutionTrackBar.Value;
                // Пропорции изображения совпадают с пропорциями PictureBox,
                // поэтому приближение мышью не искажается
                int rows = Math.Max(2, (int)Math.Round(
                    columns * (double)pictureBox.ClientSize.Height / pictureBox.ClientSize.Width));

                var fractal = new Fractal(_centerX, _centerY, _width, rows, columns, new Complex(cRe, cIm))
                {
                    IterationsLimit = iterations,
                    EscapeRadius = radius
                };

                // Progress создан в потоке UI, поэтому Report безопасно обновляет интерфейс
                var progress = new Progress<int>(p =>
                {
                    progressBar.Value = p;
                    statusLabel.Text = $"Расчет фрактала... {p}%";
                });

                // Тяжелые вычисления - в фоновом потоке, чтобы окно не зависало
                var (fractalData, bitmap) = await Task.Run(() =>
                {
                    var data = fractal.Calculate(progress);
                    return (data, CreateBitmapFromFractal(data));
                });

                // Отображаем результат
                pictureBox.Image?.Dispose();
                pictureBox.Image = bitmap;
                UpdateEmptyLabelVisibility();

                // Синхронизируем поле ширины с текущей областью
                areaWidthTextBox.Text = _width.ToString("G6", CultureInfo.InvariantCulture);

                // Статистика
                var totalPoints = rows * columns;
                var insidePoints = fractalData.Field.Cast<PointResult>().Count(r => !r.Escaped);
                var percent = insidePoints * 100.0 / totalPoints;
                statusLabel.Text = $"Готово! Точек во множестве: {insidePoints:N0}/{totalPoints:N0} ({percent:F1}%)";
                saveButton.Enabled = true;
            }
            catch (Exception ex)
            {
                statusLabel.Text = $"Ошибка: {ex.Message}";
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                saveButton.Enabled = false;
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static Bitmap CreateBitmapFromFractal(JuliaField fractalData)
        {
            // Используем painter для получения цветов
            var painter = new SimplePainter();
            var colors = painter.Paint(fractalData);

            var rows = colors.GetLength(0);
            var columns = colors.GetLength(1);

            var pixels = new int[rows * columns];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < columns; x++)
                    pixels[y * columns + x] = colors[y, x].ToArgb();

            // Быстрая запись всех пикселей за один раз (вместо SetPixel)
            var bitmap = new Bitmap(columns, rows, PixelFormat.Format32bppArgb);
            var bits = bitmap.LockBits(new Rectangle(0, 0, columns, rows),
                ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                Marshal.Copy(pixels, 0, bits.Scan0, pixels.Length);
            }
            finally
            {
                bitmap.UnlockBits(bits);
            }
            return bitmap;
        }

        // ===== Приближение в выделенной области =====

        private void PictureBox_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || pictureBox.Image == null || _busy) return;
            _selecting = true;
            _selectionStart = e.Location;
            _selection = Rectangle.Empty;
        }

        private void PictureBox_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_selecting) return;

            // Рамка сохраняет пропорции PictureBox
            int w = Math.Abs(e.X - _selectionStart.X);
            int h = (int)Math.Round(w * (double)pictureBox.ClientSize.Height / pictureBox.ClientSize.Width);
            int x = Math.Min(e.X, _selectionStart.X);
            int y = e.Y >= _selectionStart.Y ? _selectionStart.Y : _selectionStart.Y - h;

            _selection = new Rectangle(x, y, w, h);
            pictureBox.Invalidate();
        }

        private async void PictureBox_MouseUp(object? sender, MouseEventArgs e)
        {
            if (!_selecting) return;
            _selecting = false;

            var selection = _selection;
            _selection = Rectangle.Empty;
            pictureBox.Invalidate();

            // Слишком маленькая рамка - случайный клик
            if (selection.Width < 5 || selection.Height < 5) return;

            int pw = pictureBox.ClientSize.Width;
            int ph = pictureBox.ClientSize.Height;
            double areaHeight = _width * ph / pw;

            // Центр выделенной области в координатах комплексной плоскости
            double fx = (selection.X + selection.Width / 2.0) / pw;
            double fy = (selection.Y + selection.Height / 2.0) / ph;
            _centerX += _width * (fx - 0.5);
            _centerY += areaHeight * (fy - 0.5);
            _width *= (double)selection.Width / pw;

            await BuildFractalAsync();
        }

        private void PictureBox_Paint(object? sender, PaintEventArgs e)
        {
            if (_selecting && _selection.Width > 0)
            {
                using var pen = new Pen(Color.White, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
                e.Graphics.DrawRectangle(pen, _selection);
            }
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (pictureBox.Image == null)
            {
                MessageBox.Show("Сначала постройте фрактал!",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp",
                Title = "Сохранить изображение фрактала",
                FileName = $"julia_{DateTime.Now:yyyyMMdd_HHmmss}.png"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ImageFormat format = saveDialog.FilterIndex switch
                    {
                        1 => ImageFormat.Png,
                        2 => ImageFormat.Jpeg,
                        3 => ImageFormat.Bmp,
                        _ => ImageFormat.Png
                    };

                    pictureBox.Image.Save(saveDialog.FileName, format);
                    statusLabel.Text = $"Изображение сохранено: {Path.GetFileName(saveDialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Освобождение ресурсов при закрытии формы
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            pictureBox.Image?.Dispose();
            base.OnFormClosing(e);
        }
    }
}