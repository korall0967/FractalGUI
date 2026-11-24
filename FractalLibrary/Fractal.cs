namespace FractalLibrary;

/// <summary>
/// Фрактал "Множество Жюлиа" для отображения f(z) = z^2 + c, c фиксировано
/// </summary>
public class Fractal
{
    /// <summary>
    /// Создает фрактал для заданной области комплексной плоскости
    /// </summary>
    /// <param name="centerX">Координата X центра комплексной области</param>
    /// <param name="centerY">Координата Y центра комплексной области</param>
    /// <param name="width">Ширина комплексной области</param>
    /// <param name="rows">Количество строк сетки (высота изображения)</param>
    /// <param name="columns">Количество столбцов сетки (ширина изображения)</param>
    /// <param name="c">Фиксированный параметр c в формуле z^2 + c</param>
    public Fractal(double centerX, double centerY, double width, int rows, int columns, Complex c)
    {
        CenterX = centerX;
        CenterY = centerY;
        Width = width;
        Rows = rows;
        Columns = columns;
        C = c;
    }

    /// <summary>Лимит итераций</summary>
    public int IterationsLimit { get; set; } = 100;

    /// <summary>Радиус выхода: если |z| больше него, точка считается убежавшей</summary>
    public double EscapeRadius { get; set; } = 2.0;

    /// <summary>Фиксированный параметр c</summary>
    public Complex C { get; }

    /// <summary>Координата X центра комплексной области</summary>
    public double CenterX { get; }

    /// <summary>Координата Y центра комплексной области</summary>
    public double CenterY { get; }

    /// <summary>Ширина комплексной области</summary>
    public double Width { get; }

    /// <summary>Высота комплексной области, рассчитывается пропорционально ширине</summary>
    public double Height => Width * Rows / Columns;

    /// <summary>Количество строк сетки</summary>
    public int Rows { get; }

    /// <summary>Количество столбцов сетки</summary>
    public int Columns { get; }

    /// <summary>
    /// Рассчитать значения фрактала для каждой точки сетки
    /// </summary>
    /// <param name="progress">Получатель прогресса расчета, 0..100 (необязательно)</param>
    /// <returns>Структурированные данные фрактала</returns>
    public JuliaField Calculate(IProgress<int>? progress = null)
    {
        var field = new PointResult[Rows, Columns];
        double radiusSquared = EscapeRadius * EscapeRadius;
        int rowsDone = 0;

        // Строки независимы, поэтому считаем их параллельно
        Parallel.For(0, Rows, i =>
        {
            // Преобразование координат пикселя в координаты комплексной плоскости
            var y = CenterY + Height * i / (Rows - 1) - Height / 2;
            for (int j = 0; j < Columns; j++)
            {
                var x = CenterX + Width * j / (Columns - 1) - Width / 2;
                field[i, j] = Iterate(x, y, radiusSquared);
            }

            var done = Interlocked.Increment(ref rowsDone);
            progress?.Report(done * 100 / Rows);
        });

        return new JuliaField(field);
    }

    /// <summary>
    /// Выполнить итерации z = z^2 + c для начального значения z0 = x + iy.
    /// Для скорости вычисления ведутся на типе double (без создания объектов Complex).
    /// </summary>
    private PointResult Iterate(double x, double y, double radiusSquared)
    {
        double cRe = C.Re;
        double cIm = C.Im;

        for (int n = 0; n < IterationsLimit; n++)
        {
            if (x * x + y * y > radiusSquared)
                return new PointResult(n, true);

            // (x + iy)^2 + c
            var newX = x * x - y * y + cRe;
            y = 2 * x * y + cIm;
            x = newX;
        }

        return new PointResult(IterationsLimit, false);
    }
}

/// <summary>
/// Результат для одной точки: число итераций и признак того, что точка "убежала" за радиус
/// </summary>
public readonly record struct PointResult(int Iterations, bool Escaped);

/// <summary>
/// Все данные фрактала - сетка результатов
/// </summary>
public readonly record struct JuliaField(PointResult[,] Field);