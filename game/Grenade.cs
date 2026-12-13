namespace TankGame;

class Grenade : Projectile
{
    private bool heavy;
    public override float Radius => Setting.GrenadeRadius;
    protected override double Gravity => Setting.weight1;
    public override int Damage => heavy ? Setting.HeavyGrenadeDamage : Setting.GrenadeDamage;

    public Grenade(double x, double y, double vx, double vy, bool heavy)
    {
        X = x;
        Y = y;
        VX = vx;
        VY = vy;
        Active = true;
        this.heavy = heavy;

    }


    public override void Draw(Graphics g)
    {
        if (!Active) return;

        float r = Setting.GrenadeRadius;
        g.FillEllipse(Brushes.OrangeRed, (float)X - r, (float)Y - r, r * 2, r * 2);
        g.DrawEllipse(Pens.Black, (float)X - r, (float)Y - r, r * 2, r * 2);
    }
}