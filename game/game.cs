namespace TankGame;
enum Phase { Aiming, Charging, InFlight }

class Game
{
    public Tank[] Tanks { get; }
    public Bullet Bullet { get; } = new Bullet();
    public int CurrentTank { get; private set; }
    public Phase Phase { get; private set; } = Phase.Aiming;
    public double Power { get; private set; } = Setting.MinCharge;
    int powerDirection = 1;

    public Tank Active => Tanks[CurrentTank];

    public Game(Tank tank1, Tank tank2)
    {
        Tanks = new Tank[] {tank1 , tank2};
        CurrentTank  = 0;
    }

public void Update(bool left, bool right, bool up, bool down, bool space, bool F, int windowWidth, int windowHeight)
{
    if (Phase != Phase.InFlight)
    {
        int prevX = Active.x;
        if (left) Active.Move(-1, windowWidth);
        if (right) Active.Move(1, windowWidth);
        if (up) Active.ChangeAngle(Setting.AngleSpeed);
        if (down) Active.ChangeAngle(-Setting.AngleSpeed);

        Tank other = Tanks[1 - CurrentTank];
        if (Active.x < other.x + other.width && Active.x + Active.width > other.x)
            Active.x = prevX;

        Phase = space ? Phase.Charging : Phase.Aiming;
    }

    if (Phase == Phase.Charging)
    {
        Power += powerDirection * Setting.ChargeRate;
        if (Power >= Setting.MaxCharge || Power <= Setting.MinCharge)
        {
            powerDirection *= -1;
            Power = Math.Clamp(Power, Setting.MinCharge, Setting.MaxCharge);
        }
    }

    if (Phase != Phase.InFlight && F)
    {
        Bullet.Fire(Active.GetBarrelTip(), Active.angle, Power);
        Phase = Phase.InFlight;
    }

    if (Phase == Phase.InFlight)
    {
        Bullet.Update(windowWidth, windowHeight);

        var bulletRect = new RectangleF(
            (float)(Bullet.X - Setting.BulletRadius),
            (float)(Bullet.Y - Setting.BulletRadius),
            Setting.BulletRadius * 2,
            Setting.BulletRadius * 2);

        foreach (var tank in Tanks)
        {
            var tankRect = new RectangleF(tank.x, tank.y, tank.width, tank.height);

            if (bulletRect.IntersectsWith(tankRect))
            {
                tank.TakeDamage(Setting.HitDamage);
                EndTurn();
                return;
            }
        }

        if (!Bullet.BulletActive) EndTurn();
    }

    foreach (var tank in Tanks)
    {
        tank.UpdateY();
    }
}
    void EndTurn()
    {
        CurrentTank = 1 - CurrentTank;
        Power = Setting.MinCharge;
        powerDirection = 1;
        Phase = Phase.Aiming;

    }
    public void Draw(Graphics g, int windowWidth, int windowHeight)
    {

                foreach (var tank in Tanks)
                    tank.Draw(g);

                if (Phase != Phase.InFlight)
                {
                    PointF tip = Active.GetBarrelTip();
                    List<PointF> path = Bullet.GetTrajectory(tip.X, tip.Y, Active.angle, Power, windowWidth);
                    if (path.Count > 1)
                    {
                        using Pen pen = new Pen(Color.FromArgb(180, Color.Cyan), 2)
                        {
                            DashStyle = System.Drawing.Drawing2D.DashStyle.Dot
                        };
                        g.DrawLines(pen, path.ToArray());
                    }
                }

                if (Phase == Phase.InFlight)
                    Bullet.Draw(g);

                float barY = Setting.HealthBarMargin;
                DrawHealthBar(g, Tanks[0], Setting.HealthBarMargin, barY);
                DrawHealthBar(g, Tanks[1], windowWidth - Setting.HealthBarMargin - Setting.HealthBarWidth, barY);
            }

            void DrawHealthBar(Graphics g, Tank t, float x, float y)
            {
                float fraction = t.health / (float)Setting.StartHP;
                g.FillRectangle(Brushes.Gray, x, y, Setting.HealthBarWidth, Setting.HealthBarHeight);
                g.FillRectangle(Brushes.LimeGreen, x, y, Setting.HealthBarWidth * fraction, Setting.HealthBarHeight);
            }
    }
