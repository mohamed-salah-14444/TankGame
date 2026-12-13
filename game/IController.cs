namespace TankGame;

interface IController
{
    bool Left { get; }
    bool Right { get; }
    bool Up { get; }
    bool Down { get; }
    bool Fire { get; }
    bool Pause { get; }
}
