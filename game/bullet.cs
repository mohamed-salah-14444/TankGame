namespace TankGame;

 class Bullet : Projectile
{
    private bool heavy;
    public PointF ImpactPoint { get; private set; }
    public override float Radius => heavy ? Setting.Bullet2Radius : Setting.Bullet1Radius;
    protected override double Gravity => heavy ? Setting.weight2 : Setting.weight1;
    public override int Damage => heavy ? Setting.HeavyHitDamage : Setting.HitDamage;
    public Color BulletColor { get; private set; }

    public void Fire(PointF start, double angleDeg, double power, bool Heavy)
    {
        heavy = Heavy;
        if (Heavy)
        {
            BulletColor = Color.HotPink;
        }
        else
        {
            BulletColor = Color.LightBlue;
        }
        X = start.X;
        Y = start.Y;

        double angleRad = angleDeg * Math.PI / 180;
        VX = power * Math.Cos(angleRad);
        VY = -power * Math.Sin(angleRad);

        Active = true;
        HitGround = false;
    }

public override void Update(int windowWidth, int windowHeight)
{
    if (!Active) return;

    for (int i = 0; i < Setting.BulletSubSteps; i++)
    {
        X += VX / Setting.BulletSubSteps;
        Y += VY / Setting.BulletSubSteps;
        VY += Gravity / Setting.BulletSubSteps;

        if (X < 0 || X >= windowWidth || Y >= windowHeight)
        {
            Active = false;
            break;
        }

        if (Y >= Ground.GetHeight((int)X))
        {
            Active = false;
            HitGround = true;
            ImpactPoint = new PointF((float)X, (float)Y);
            break;
        }
    }
}



    public override void Draw(Graphics g)
    {
        if (Active)
        {
            using var brush = new SolidBrush(BulletColor);
            float radius = Radius; 
            g.FillEllipse(brush, (float)X - radius, (float)Y - radius, radius * 2, radius * 2);
        }
    }


    public static List<PointF> GetTrajectory(float startX, float startY, double angleDeg, double power, double gravity, int windowWidth)
    {
        var points = new List<PointF>();
        double angleRad = angleDeg * Math.PI / 180;
        double vx = power * Math.Cos(angleRad);
        double vy = -power * Math.Sin(angleRad);
        double x = startX;
        double y = startY;
        points.Add(new PointF((float)x, (float)y));

        bool landed = false;
        while (!landed)
        {
            for (int i = 0; i < Setting.BulletSubSteps; i++)
            {
                x += vx / Setting.BulletSubSteps;
                y += vy / Setting.BulletSubSteps;
                vy += gravity / Setting.BulletSubSteps;

                if (x < 0 || x >= windowWidth || y >= Ground.GetHeight((int)x))
                {
                    landed = true;
                    break;
                }
            }
            points.Add(new PointF((float)x, (float)y));
        }
        return points;
    }
}