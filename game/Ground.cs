namespace TankGame;
static class Ground
{
    public static int[] Heights { get; private set; } = Array.Empty<int>();

public static void Initialize(int width, int baseLevel, int amplitude, double waves)
{
    Heights = new int[Math.Max(0, width)];

    var rng = new Random();
    const int layers = 3;
    double[] frequency = new double[layers];
    double[] phase = new double[layers];
    double[] weight = new double[layers];
    double totalWeight = 0;

    for (int i = 0; i < layers; i++)
    {
        frequency[i] = 1 + rng.NextDouble() * waves * (i + 1);
        phase[i] = rng.NextDouble() * 2 * Math.PI;
        weight[i] = (0.3 + rng.NextDouble()) / (i + 1);
        totalWeight += weight[i];
    }

    for (int x = 0; x < Heights.Length; x++)
    {
        double t = (double)x / Math.Max(1, Heights.Length - 1);
        double sum = 0;

        for (int i = 0; i < layers; i++)
            sum += weight[i] / totalWeight * Math.Sin(t * frequency[i] * 2 * Math.PI + phase[i]);

        Heights[x] = baseLevel - (int)(amplitude * sum);
    }
}
    public static int GetHeight(int x)
    {
        if (Heights.Length == 0)
            return 0;

        x = Math.Clamp(x, 0, Heights.Length - 1);
        return Heights[x];
    }
    public static void Dig(int centerX, int centerY, int radius)
{
    for (int x = centerX - radius; x <= centerX + radius; x++)
    {
        if (x < 0 || x >= Heights.Length) continue;

        int dx = x - centerX;

        int bottomY = centerY + (int)Math.Sqrt(radius * radius - dx * dx);

        if (Heights[x] < bottomY)
            Heights[x] = bottomY;
    }
}

    public static void Draw(Graphics g, int windowHeight)
    {
        for (int x = 0; x < Heights.Length; x++)
        {
            g.FillRectangle(Brushes.MidnightBlue, x, Heights[x], 1, windowHeight - Heights[x]);
        }
    }
}