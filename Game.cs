using MidnightZoomies.Models;
namespace MidnightZoomies;

public class Game
{
    private readonly Map _map;
    private readonly Cat _cat;
    private int _score;

    private readonly Dictionary<char, Item> _items = new Dictionary<char, Item>
    {
        { 'v', new Item("vase", 'v', 30, 25) },
        { 'p', new Item("pencil", 'p', 5, 1) },
    };

    public Game(Map map)
    {
        _map = map;

        (int catX, int catY) = _map.FindCat();
        _cat = new Cat(catX, catY);

        // The '&' only marks the start; the cat draws itself on top, so the map shouldn't.
        _map.ClearTile(catX, catY);
    }

    public void Run()
    {
        Console.Clear();
        Console.CursorVisible = false;

        while (true)
        {
            _map.Draw();
            _cat.Draw();
            DrawStatus();

            ConsoleKeyInfo keyInfo = Console.ReadKey(true); // true = don't echo the key

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                return;
            }

            (int dx, int dy) = GetDirection(keyInfo.Key);
            int newX = _cat.X + dx;
            int newY = _cat.Y + dy;

            // Read it before moving: we need to know if it was an item after the cat steps on it.
            char targetTile = _map.TileAt(newX, newY);

            if (_map.IsWalkable(newX, newY))
            {
                _cat.Y = newY;
                _cat.X = newX;

                if (_items.TryGetValue(targetTile, out Item? item))
                {
                    _score += item.Points;
                    _map.ClearTile(newX, newY);
                }
            }
        }
    }

    private void DrawStatus()
    {
        Console.SetCursorPosition(0, _map.Height); // first row below the map
        Console.WriteLine($"Cat position: ({_cat.X}, {_cat.Y}) | Score: {_score}");
    }

    // Up is y - 1 because row 0 is at the top.
    private static (int DX, int DY) GetDirection(ConsoleKey key)
    {
        return key switch
        {
            ConsoleKey.W or ConsoleKey.UpArrow => (0, -1),
            ConsoleKey.S or ConsoleKey.DownArrow => (0, 1),
            ConsoleKey.A or ConsoleKey.LeftArrow => (-1, 0),
            ConsoleKey.D or ConsoleKey.RightArrow => (1, 0),
            _ => (0, 0),
        };
    }
}
