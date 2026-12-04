using MidnightZoomies.Models;
using MidnightZoomies;

// Path is relative to bin/Debug/net10.0/; the .csproj copies the level file there.
Map map = new Map(LoadMap("Levels/level1.txt"));

Game game = new Game(map);
game.Run();


// Kept out of Map so Map doesn't care where its lines come from.
static string[] LoadMap(string path)
{
    return File.ReadAllLines(path);
}
