namespace TankGame;
 public  class Bullet
{
    /*
    bool bullet1fired = false;
    bool bullet2fired = false;
    bool doubleBullet1 = false;
    bool doubleBullet2 = false;
    */

    public double X { get; private set; }
    public double Y { get; private set; }
    public double VX { get; private set; }
    public double VY { get; private set; }
    public bool BulletActive { get; private set; }

    public bool HitGround { get; private set; }
    public PointF ImpactPoint { get; private set; }

    public void Fire(PointF start, double angleDeg, double power)
    {
        X = start.X;
        Y = start.Y;

        double angleRad = angleDeg * Math.PI / 180;
        VX = power * Math.Cos(angleRad);
        VY = -power * Math.Sin(angleRad);

        BulletActive = true;
        HitGround = false;
    }

public void Update(int windowWidth, int windowHeight)
{
    if (!BulletActive) return;

    for (int i = 0; i < Setting.BulletSubSteps; i++)
    {
        X += VX / Setting.BulletSubSteps;
        Y += VY / Setting.BulletSubSteps;
        VY += Setting.Gravity / Setting.BulletSubSteps;

        if (X < 0 || X >= windowWidth || Y >= windowHeight)
        {
            BulletActive = false;
            break;
        }

        if (Y >= Ground.GetHeight((int)X))
        {
            BulletActive = false;
            HitGround = true;
            ImpactPoint = new PointF((float)X, (float)Y);
            break;
        }
    }
}



    public void Draw(Graphics g)
    {
        if (BulletActive)
        {
            using var brush = new SolidBrush(Color.Black);
            float radius = Setting.BulletRadius; 
            g.FillEllipse(brush, (float)X - radius, (float)Y - radius, radius * 2, radius * 2);
        }
    }


   public static List<PointF> GetTrajectory(float startX, float starty, double angleDeg, double power, int windowWidth)
    {
    var points = new List<PointF>();
    double angleRad = angleDeg * Math.PI / 180;
    double vx = power * Math.Cos(angleRad);
    double vy = -power * Math.Sin(angleRad);
    double x = startX;
    double y = starty;
    const double gravity = Setting.Gravity;
    points.Add(new PointF((float)x, (float)y));

    while (x >= 0 && x < windowWidth && y <  Ground.GetHeight((int)x))
        {
            x += vx;
            y += vy;
            vy += gravity; 
            points.Add(new PointF((float)x, (float)y));

            if (x >= 0 && x < windowWidth && y >= Ground.GetHeight((int)x))
                break;
        }
    return points;
    }
}