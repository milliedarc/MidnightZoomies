// ===== 1. LOAD THE LEVEL =====
// Read the level file into an array of strings, one string per line of the file.
// Like PHP's file('Levels/level1.txt', FILE_IGNORE_NEW_LINES).
// The path is relative to bin/Debug/net10.0/, which is why the .csproj copies the file there.
string[] lines = File.ReadAllLines("Levels/level1.txt");


// ===== 2. FIND THE CAT'S START POSITION =====
// These hold the RESULT of the search. They're declared out here (not inside the loops)
// so they still exist after the loops finish (scope).
int catX = 0; // column (left to right)
int catY = 0; // row (top to bottom)

// Check every square of the map: the outer loop goes down the rows (y),
// the inner loop goes across the characters in that row (x).
for (int y = 0; y < lines.Length; y++)
{
    for (int x = 0; x < lines[y].Length; x++)
    {
        char tile = lines[y][x];
        // lines[y] is one row (a string); lines[y][x] is one character in it (a char).
        // A char uses single quotes: '&'. A string would be double quotes: "&".
        if (tile == '&')
        {
            // Found the start marker: remember where it is.
            catX = x;
            catY = y;
        }
    }
}


// ===== 3. REMOVE THE MARKER FROM THE MAP =====
// The '&' in the file only marks where the cat STARTS. We replace it with floor (' ')
// so the map is just walls/items, and we draw the cat separately on top (step 5).
// Strings can't be edited in place (they're immutable), so .Replace() makes a NEW
// string and we put it back into the array at the cat's row.
lines[catY] = lines[catY].Replace('&', ' ');

Console.Clear(); // clear the console so we can draw the map fresh
Console.CursorVisible = false; // hide the text cursor so it doesn't flicker on top of the cat

while (true)
{
    DrawMap(lines);
    DrawCat(catX, catY);
    DrawStatus(catX, catY, lines.Length); // lines.Length = number of rows, so the status goes just under the map

    ConsoleKeyInfo keyInfo = Console.ReadKey(true); // wait for the player to press a key; true = don't show the key in the console

    int newX = catX; // start with the cat's current position
    int newY = catY;

    switch (keyInfo.Key) // check which key the player pressed
    {
        case ConsoleKey.W: // W = up
        case ConsoleKey.UpArrow:
            newY--; // move the cat up one row
            break;

        case ConsoleKey.S: // S = down
        case ConsoleKey.DownArrow:
            newY++; // move the cat down one row
            break;

        case ConsoleKey.A: // A = left
        case ConsoleKey.LeftArrow:
            newX--; // move the cat left one column
            break;

        case ConsoleKey.D: // D = right
        case ConsoleKey.RightArrow:
            newX++; // move the cat right one column
            break;
        case ConsoleKey.Escape: // Escape = quit
            return; // exit the Main() method, which ends the program
    }

    char targetTile = lines[newY][newX]; // what is in the square the cat is trying to move into?

    if (IsWalkable(targetTile))
    {
        catY = newY;
        catX = newX;
    }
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
    Console.SetCursorPosition(catX, catY);
    Console.ForegroundColor = ConsoleColor.Yellow; // colour for whatever we write next (ConsoleColor is an enum)
    Console.Write('&');                            // Write (not WriteLine) = no line break after it
    Console.ResetColor();                          // back to the normal colour
}

// The line under the map. For now it shows the cat's position (debug info);
// in Milestone 2 it will show the score and noise meter.
static void DrawStatus(int catX, int catY, int row)
{
    Console.SetCursorPosition(0, row); // move below the map so we don't print on top of it
    Console.WriteLine($"Cat position: ({catX}, {catY})"); // $"..." lets you put {variables} inside the text
}

static bool IsWalkable(char tile)
{
    return tile != '#';
}