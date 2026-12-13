namespace TankGame;

class KeyboardController : IController
{
    public bool Left { get; private set; }
    public bool Right { get; private set; }
    public bool Up { get; private set; }
    public bool Down { get; private set; }
    public bool Fire { get; private set; }
    public bool Pause { get; private set; }

    public void SetKey(Keys key, bool down)
    {
        switch (key)
        {
            case Keys.Left:   Left = down;  break;
            case Keys.Right:  Right = down; break;
            case Keys.Up:     Up = down;    break;
            case Keys.Down:   Down = down;  break;
            case Keys.Space:  Fire = down;  break;
            case Keys.Escape: Pause = down; break;
        }
    }

    public void ReleaseAll()
    {
        Left = Right = Up = Down = Fire = Pause = false;
    }
}
