// ===== 1. LOAD THE LEVEL =====
// The path is relative to bin/Debug/net10.0/, which is why the .csproj copies the file there.
string[] lines = LoadMap("Levels/level1.txt");

// ===== 2. FIND THE CAT'S START POSITION =====
// FindCat returns a tuple (two values in one); this line unpacks it into two variables
// (deconstruction), like PHP's [$catX, $catY] = findCat($lines);
(int catX, int catY) = FindCat(lines);

// ===== 3. REMOVE THE MARKER FROM THE MAP =====
// The '&' in the file only marks where the cat STARTS. We replace it with floor (' ')
// so the map is just walls/items, and we draw the cat separately on top.
// Strings can't be edited in place (they're immutable), so .Replace() makes a NEW
// string and we put it back into the array at the cat's row.
lines[catY] = lines[catY].Replace('&', ' ');

// ===== 4. GAME LOOP =====
Console.Clear(); // clear the console once, before the loop
Console.CursorVisible = false; // hide the text cursor so it doesn't flicker on top of the cat

int score = 0;

while (true)
{
    DrawMap(lines);
    DrawCat(catX, catY);
    DrawStatus(catX, catY, lines.Length, score); // lines.Length = number of rows, so the status goes just under the map

    ConsoleKeyInfo keyInfo = Console.ReadKey(true); // wait for the player to press a key; true = don't show the key in the console

    if (keyInfo.Key == ConsoleKey.Escape) // if the player pressed Esc, exit the game
    {
        return;
    }

    (int dx, int dy) = GetDirection(keyInfo.Key); // get the direction to move based on the key pressed
    int newX = catX + dx; // where the cat wants to go = where it is now + the direction
    int newY = catY + dy;

    char targetTile = lines[newY][newX]; // what is in the square the cat is trying to move into?

    if (IsWalkable(targetTile))
    {
        catY = newY;
        catX = newX;

        if (targetTile == 'v' || targetTile == 'b')
        {
            score++;
            ClearTile(lines, newX, newY); // remove the item from the map
        }
    }
}


// ===== METHODS =====

// Read the level file into an array of strings, one per line.
// Like PHP's file($path, FILE_IGNORE_NEW_LINES).
static string[] LoadMap(string path)
{
    return File.ReadAllLines(path);
}

// Search every square for the '&' start marker and return its position as a tuple.
static (int X, int Y) FindCat(string[] lines)
{
    // The outer loop goes down the rows (y), the inner loop goes across the characters (x).
    for (int y = 0; y < lines.Length; y++)
    {
        for (int x = 0; x < lines[y].Length; x++)
        {
            char tile = lines[y][x]; // lines[y] is one row (a string); [x] is one character in it (a char)
            if (tile == '&')
            {
                return (x, y); // found it: hand back the position and leave the method right away
            }
        }
    }

    // We only get here if the loops finished without finding the cat.
    throw new Exception("No cat start marker '&' found in the level file.");
}

static void DrawMap(string[] lines)
{
    Console.SetCursorPosition(0, 0); // move the cursor to the top-left corner so we draw over the old map

    foreach (string line in lines)
    {
        Console.WriteLine(line);
    }
}

static void DrawCat(int catX, int catY)
{
    Console.SetCursorPosition(catX, catY); // careful: (x, y), the opposite order from lines[y][x]
    Console.ForegroundColor = ConsoleColor.Yellow; // colour for whatever we write next (ConsoleColor is an enum)
    Console.Write('&');                            // Write (not WriteLine) = no line break after it
    Console.ResetColor();                          // back to the normal colour
}

// The line under the map. For now it shows the cat's position (debug info);
// in Milestone 2 it will show the score and noise meter.
static void DrawStatus(int catX, int catY, int row, int score)
{
    Console.SetCursorPosition(0, row); // move below the map so we don't print on top of it
    Console.WriteLine($"Cat position: ({catX}, {catY}) | Score: {score}"); // $"..." lets you put {variables} inside the text
}

// Can the cat step onto this tile? (Named positively so `if (IsWalkable(...))` reads naturally.)
static bool IsWalkable(char tile)
{
    return tile switch
    {
        '#' => false, // wall
        'v' => true, // vase
        'b' => true, // book
        ' ' => true,  // floor
        'z' => true,  // sleeping human
        _ => false,   // anything else (shouldn't happen)
    };
}

static (int DX, int DY) GetDirection(ConsoleKey key)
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

static void ClearTile(string[] lines, int x, int y)
{
    string row = lines[y];
    char[] chars = row.ToCharArray();
    chars[x] = ' '; // replace the character at (x, y) with a space
    lines[y] = new string(chars); // convert the char array back to a string and put it back in the array
}