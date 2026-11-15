namespace TankGame;
 class Ground
{
    // Each value is the screen Y of the ground surface in that column.
    // Y grows downward, so a smaller value means higher ground.
    public static int[] Heights { get; private set; } = Array.Empty<int>();

    public static void Initialize(int width, int baseLevel, int amplitude, double waves)
    {
        Heights = new int[Math.Max(0, width)];

        for (int x = 0; x < Heights.Length; x++)
        {
            // t goes from 0 to PI across the window, so Sin(t) goes 0 -> 1 -> 0
            double t = (double)x / Math.Max(1, Heights.Length - 1);
            Heights[x] = baseLevel - (int)(amplitude * Math.Sin(t * waves * 2 * Math.PI));
        }
    }

    public static int GetHeight(int x)
    {
        if (Heights.Length == 0)
            return 0;

        x = Math.Clamp(x, 0, Heights.Length - 1);
        return Heights[x];
    }

    public static void Draw(Graphics g, int windowHeight)
    {
        for (int x = 0; x < Heights.Length; x++)
        {
            g.FillRectangle(Brushes.SaddleBrown, x, Heights[x], 1, windowHeight - Heights[x]);
        }
    }
}