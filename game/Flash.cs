namespace TankGame;

// One explosion flash: grows and fades out over Setting.ExplosionDuration ticks.
class Flash
{
    public float X { get; }
    public float Y { get; }
    public float MaxRadius { get; }
    int timer = Setting.ExplosionDuration;

    public bool Done => timer <= 0;

    public Flash(float x, float y, float maxRadius)
    {
        X = x;
        Y = y;
        MaxRadius = maxRadius;
    }

    public void Update()
    {
        if (timer > 0) timer--;
    }

    public void Draw(Graphics g)
    {
        if (Done) return;

        float progress = 1f - ((float)timer / Setting.ExplosionDuration);
        float radius = progress * MaxRadius;
        int alpha = Math.Clamp((int)((1f - progress) * 255), 0, 255);

        using var brush = new SolidBrush(Color.FromArgb(alpha, Color.OrangeRed));
        g.FillEllipse(brush, X - radius, Y - radius, radius * 2, radius * 2);
    }
}
