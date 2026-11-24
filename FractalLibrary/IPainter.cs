using System.Drawing;

namespace FractalLibrary;

/// <summary>
/// Интерфейс для преобразования данных фрактала в цвета
/// </summary>
public interface IPainter
{
    public Color[,] Paint(JuliaField fractal);
}