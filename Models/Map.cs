namespace MidnightZoomies.Models;

public class Map
{
    private string[] _lines;

    public Map(string[] lines)
    {
        _lines = lines;
    }

    public int Height => _lines.Length;

    public void Draw()
    {
        for (int y = 0; y < _lines.Length; y++)
        {
            Console.SetCursorPosition(0, y);
            Console.WriteLine(_lines[y]);
        }
    }

    public (int X, int Y) FindCat()
    {
        for (int y = 0; y < _lines.Length; y++)
        {
            for (int x = 0; x < _lines[y].Length; x++)
            {
                if (_lines[y][x] == '&')
                {
                    return (x, y);
                }
            }
        }

        throw new Exception("No cat start marker '&' found in the level file.");
    }

    public char TileAt(int x, int y)
    {
        return _lines[y][x];
    }

    public bool IsWalkable(int x, int y)
    {
        char tile = TileAt(x, y);
        return tile switch
        {
            '#' => false,
            'v' => true,
            'p' => true,
            ' ' => true,
            'z' => true, // on purpose for now; might wake the human later
            _ => false,
        };
    }

    // Not .Replace(): that would clear every matching char in the row.
    public void ClearTile(int x, int y)
    {
        char[] chars = _lines[y].ToCharArray();
        chars[x] = ' ';
        _lines[y] = new string(chars);
    }
}
