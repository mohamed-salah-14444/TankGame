namespace TankGame;

static class PacketParser
{
    public const int AdcMax = 4095;   
    public static int Dropped { get; private set; }   
    private static bool Drop()
{
    Dropped++;
    return false;
}

    public static bool TryParsePacket(string? line, out int x, out int y, out bool button, out bool pause)
    {
        x = 0;
        y = 0;
        button = false;
        pause = false;

        if (string.IsNullOrWhiteSpace(line))
        {
            return Drop();
        }

        line = line.Trim();

        string[] fields = line.Split(',');
        if (fields.Length != 4)   // X,Y,Button,Pause
        {
            return Drop();
        }

        if (!int.TryParse(fields[0], out x) || !int.TryParse(fields[1], out y) || !int.TryParse(fields[2], out int buttonField) || !int.TryParse(fields[3], out int pauseField))
        {
            return Drop();
        }   

        if (x < 0 || x > AdcMax || y < 0 || y > AdcMax)
        {
            return Drop();
        }

        if ((buttonField != 0 && buttonField != 1) || (pauseField != 0 && pauseField != 1))
        {
            return Drop();
        }


        button = buttonField == 1;
        pause = pauseField == 1;
        return true;    
    }
}
