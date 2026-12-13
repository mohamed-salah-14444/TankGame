using System.Diagnostics;

namespace TankGame;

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
            Debug.WriteLine($"Logger could not write: {ex.Message}");
        }
    }
}
