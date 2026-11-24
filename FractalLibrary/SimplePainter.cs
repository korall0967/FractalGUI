using System.Drawing;

namespace FractalLibrary;

/// <summary>
/// Простая окраска: точки множества - черные, убежавшие точки
/// окрашиваются по числу итераций (циклическая палитра по оттенку)
/// </summary>
public class SimplePainter : IPainter
{
    public Color[,] Paint(JuliaField fractal)
    {
        var rows = fractal.Field.GetLength(0);
        var columns = fractal.Field.GetLength(1);
        var colors = new Color[rows, columns];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                var point = fractal.Field[i, j];

                if (!point.Escaped)
                {
                    colors[i, j] = Color.Black;
                    continue;
                }

                var hue = (point.Iterations * 12) % 360;
                colors[i, j] = FromHsv(hue, 0.85, 1.0);
            }
        }

        return colors;
    }

    private static Color FromHsv(double h, double s, double v)
    {
        var c = v * s;
        var x = c * (1 - Math.Abs(h / 60 % 2 - 1));
        var m = v - c;

        (double r, double g, double b) = (int)(h / 60) switch
        {
            0 => (c, x, 0.0),
            1 => (x, c, 0.0),
            2 => (0.0, c, x),
            3 => (0.0, x, c),
            4 => (x, 0.0, c),
            _ => (c, 0.0, x)
        };

        return Color.FromArgb(
            (int)Math.Round((r + m) * 255),
            (int)Math.Round((g + m) * 255),
            (int)Math.Round((b + m) * 255));
    }
}