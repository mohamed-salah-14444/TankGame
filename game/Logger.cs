using System.Diagnostics;

namespace TankGame;

// Writes one line per event to game.log (next to the .exe). Used for state changes,
// controller problems and crashes. Logging must NEVER crash the game.
static class Logger
{
    static readonly string filePath = Path.Combine(AppContext.BaseDirectory, "game.log");

    public static void Write(string message)
    {
        try
        {
            string line = DateTime.Now.ToString("HH:mm:ss.fff") + " " + message;
            using (var writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine(line);
            }
        }
        catch (IOException ex)
        {
            // File locked: skip this line, but leave a trace in the debug output
            Debug.WriteLine($"Logger could not write: {ex.Message}");
        }
    }
}
