namespace TankGame;
class Grenade
{
    public double X { get; private set; }
    public double Y { get; private set; }
    public double VX { get; private set; }
    public double VY { get; private set; }
    public bool Active { get; private set; }
    public bool HitGround { get; private set; }
    public void Kill() { Active = false; }

    public Grenade(double x, double y, double vx, double vy)
    {
        X = x;
        Y = y;
        VX = vx;
        VY = vy;
        Active = true;
    }

    public void Update(int windowWidth, int windowHeight)
    {
        if (!Active) return;
        X += VX;
        Y += VY;
        VY += Setting.weight1;
        if (X < 0 || X >= windowWidth || Y >= windowHeight)
        {
            Active = false;
            return;
        }
        if (Y >= Ground.GetHeight((int)X))
        {
            Active = false;
            HitGround = true;
        }
    }

    public void Draw(Graphics g)
    {
        if (!Active) return;

        float r = Setting.GrenadeRadius; // radius of the circle
        g.FillEllipse(Brushes.OrangeRed, (float)X - r, (float)Y - r, r * 2, r * 2);
        g.DrawEllipse(Pens.Black, (float)X - r, (float)Y - r, r * 2, r * 2);
    }
}