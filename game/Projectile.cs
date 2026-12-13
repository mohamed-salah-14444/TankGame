namespace TankGame;
abstract class Projectile
{
    public double X { get; protected set; }
    public double Y { get; protected set; }
    public double VX { get; protected set; }
    public double VY { get; protected set; }
    public bool Active { get; protected set; }
    public bool HitGround { get; protected set; }

    public abstract float Radius { get; }
    protected abstract double Gravity { get; }
    public abstract int Damage { get; }

    public RectangleF Bounds => new RectangleF((float)(X - Radius), (float)(Y - Radius), Radius * 2, Radius * 2);

    public void Kill() => Active = false;

    public virtual void Update(int windowWidth, int windowHeight)
    {
        if (!Active) return;
        X += VX;
        Y += VY;
        VY += Gravity;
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

    public virtual bool OnHit(Tank tank)
    {
        bool dead = tank.TakeDamage(Damage);
        Kill();
        return dead;  
    }

    public abstract void Draw(Graphics g);
}
