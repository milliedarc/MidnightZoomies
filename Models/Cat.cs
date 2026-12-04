namespace MidnightZoomies.Models;

public class Cat
{
    public int X { get; set; }
    public int Y { get; set; }

    public Cat(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Draw()
    {
        Console.SetCursorPosition(X, Y); // (x, y): the opposite order from lines[y][x]
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write('&');
        Console.ResetColor();
    }
}
