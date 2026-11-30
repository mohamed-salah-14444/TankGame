using System.Diagnostics;
using System.IO.Ports;

namespace TankGame;

enum LinkState { NotConnected, Connected, Lost }

class JoystickInput
{
    SerialPort? port;

    // ---- Controller-lost skeleton (fill in the TODOs) ----
    public LinkState State { get; private set; } = LinkState.NotConnected;
    public bool JustLost { get; private set; }         
    Stopwatch sinceLastPacket = new Stopwatch();        
    Stopwatch sinceLastRetry = Stopwatch.StartNew();   
    int timeouts;  
    void MarkLost(string reason)
    {
        Logger.Write($"controller lost: {reason}");
        Close();
        if (State == LinkState.Connected)
        {
            State = LinkState.Lost;
            JustLost = true;
        }
    }

    public bool Connected => port != null && port.IsOpen;
    public bool Left => X <  Setting.JoystickCenter - Setting.JoystickDeadZone;
    public bool Right => X > Setting.JoystickCenter + Setting.JoystickDeadZone;
    public bool Up => Y < Setting.JoystickCenter - Setting.JoystickDeadZone;
    public bool Down => Y > Setting.JoystickCenter + Setting.JoystickDeadZone;

    public int X { get; private set; } = Setting.JoystickCenter;
    public int Y { get; private set; } = Setting.JoystickCenter;
    public bool Button { get; private set; }
    public bool Pause { get; private set; }     // the pause push button (replaces Esc)

    public void Open()
    {   try
        {
        port = new SerialPort(Setting.ComPort, Setting.BaudRate);
        port.NewLine = "\n";
        port.ReadTimeout = Setting.SerialReadTimeoutMs;
        port.Open();
        State = LinkState.Connected;
        sinceLastPacket.Restart();
        Logger.Write("controller connected");
        }
        catch (IOException ex)
        {
            port?.Dispose();
            port = null;
            if (State != LinkState.NotConnected) Logger.Write($"reconnect failed: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            port?.Dispose();
            port = null;
            if (State != LinkState.NotConnected) Logger.Write($"reconnect failed: {ex.Message}");
        }   
    }

    public void Update()
    {
        JustLost = false;

        // Cable pulled: .NET closes the port by itself, so this must be checked BEFORE the retry block
        if (State == LinkState.Connected && (port == null || !port.IsOpen))
            MarkLost("port is no longer open");

        if ((port == null || !port.IsOpen) && sinceLastRetry.ElapsedMilliseconds > Setting.ReconnectIntervalMs)        {
            Open();
            sinceLastRetry.Restart();
        }

        try
        {
        if (port == null || !port.IsOpen) return;  
          while(port.BytesToRead >0)
            {
                string line = port.ReadLine();
                if (PacketParser.TryParsePacket(line, out int x, out int y, out bool button, out bool pause))
                {
                    X = x;
                    Y = y;
                    Button = button;
                    Pause = pause;
                    sinceLastPacket.Restart();
                }
            }
        }
        catch (TimeoutException) { timeouts++; }
        catch (IOException ex) { MarkLost("IO error: " + ex.Message); }
        catch (InvalidOperationException ex) { MarkLost("port closed: " + ex.Message); }
        if ( State == LinkState.Connected && sinceLastPacket.ElapsedMilliseconds > Setting.SignalTimeoutMs)
            {
                MarkLost("no packets for 500 ms");

            }

    }

    public void Close()
    {
        if (port != null )
        {
            if ( port.IsOpen)
            port.Close();
            port.Dispose();
        }
        
        port = null;

        X = Setting.JoystickCenter;
        Y = Setting.JoystickCenter;
        Button = false;
        Pause = false;
    }
}
