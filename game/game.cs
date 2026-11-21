namespace TankGame;
enum Phase { Aiming, Charging, InFlight , GameOver }

class Game
{
    public Tank[] Tanks { get; }
    public Bullet Bullet { get; } = new Bullet();
    public int CurrentTank { get; private set; }
    public Phase Phase { get; private set; } = Phase.Aiming;
    public double Power { get; private set; } = Setting.MinCharge;
    public int powerDirection = 1;
    public int Winner { get; private set; }
    public int FlashPositionx { get; private set; } 
    public int FlashPositiony { get; private set; }
    public int ExplosionTimer { get; private set; } = 0;
    public bool Paused { get; private set; } = false;
    public int HeavyOwner { get; private set; } = -1;
    public bool CurrentBulletHeavy ;
    public bool BoxAvelable { get; private set; } = true;

    public Tank Active => Tanks[CurrentTank];

    public Rectangle GetRestartButton(int windowWidth, int windowHeight)
    {
        return new Rectangle(
            (windowWidth - Setting.RestartButtonWidth) / 2,  windowHeight / 2 + 50,  Setting.RestartButtonWidth,  Setting.RestartButtonHeight);
    }

    RectangleF GetBoxRect(int windowWidth)
{
    float x = (windowWidth / 2) - (Setting.HeavyBoxWidth / 2);
    float y = Ground.GetHeight((int)(windowWidth / 2)) - Setting.HeavyBoxHeight;
    return new RectangleF(x, y, Setting.HeavyBoxWidth, Setting.HeavyBoxHeight);
}

    public Game(Tank tank1, Tank tank2)
    {
        Tanks = new Tank[] {tank1 , tank2};
        CurrentTank  = 0;
    }

public void Update(bool left, bool right, bool up, bool down, bool space, bool F, bool esc, int windowWidth, int windowHeight)
{
    if (Phase != Phase.GameOver && esc)
        {
            Paused = !Paused;
        }
    if (Paused) return;

    if (ExplosionTimer > 0) ExplosionTimer--;
    if (Phase == Phase.GameOver) return;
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
        if (BoxAvelable && GetBoxRect(windowWidth).IntersectsWith(new RectangleF(Active.x, Active.y, Active.width, Active.height)))
            {
                HeavyOwner = CurrentTank;
                BoxAvelable = false;
                EndTurn();
                return;
            }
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
        CurrentBulletHeavy = (HeavyOwner == CurrentTank);

        Bullet.Fire(Active.GetBarrelTip(), Active.angle, Power, CurrentBulletHeavy);
        Phase = Phase.InFlight;
        if (CurrentBulletHeavy) HeavyOwner = -1; 
    }

    if (Phase == Phase.InFlight)
    {
        Bullet.Update(windowWidth, windowHeight);

        var bulletRect = new RectangleF(
            (float)(Bullet.X - Bullet.Radius),
            (float)(Bullet.Y - Bullet.Radius),
            Bullet.Radius * 2,
            Bullet.Radius * 2);

        if (BoxAvelable && bulletRect.IntersectsWith(GetBoxRect(windowWidth)))
        {
            HeavyOwner = CurrentTank;
            BoxAvelable = false;
            EndTurn();
            return;
        }
        for (int i = 0; i < Tanks.Length; i++)
        {
            var tank = Tanks[i];
            var tankRect = new RectangleF(tank.x, tank.y, tank.width, tank.height);

            if (bulletRect.IntersectsWith(tankRect))
            {
                Explode((int)Bullet.X, (int)Bullet.Y, CurrentBulletHeavy ? Setting.Crater2Radius : Setting.Crater1Radius);
                if (tank.TakeDamage(CurrentBulletHeavy ? Setting.HeavyHitDamage : Setting.HitDamage))
                {
                    Winner = 1 - i;
                    Phase = Phase.GameOver;
                }
                else
                {
                    EndTurn();
                }
                return;
            }
        }

        if (!Bullet.BulletActive)
            {
                if (Bullet.HitGround)
                
                    Explode((int)Bullet.ImpactPoint.X, (int)Bullet.ImpactPoint.Y, CurrentBulletHeavy ? Setting.Crater2Radius : Setting.Crater1Radius);
             
            EndTurn();
            }
        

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
    void Explode(int x, int y, int craterRadius )
    {
        FlashPositionx = x;
        FlashPositiony = y;
        ExplosionTimer = Setting.ExplosionDuration;
        Ground.Dig(x, y, craterRadius); 


    }
    
    public void Draw(Graphics g, int windowWidth, int windowHeight)
    {
        foreach (var tank in Tanks)
            tank.Draw(g);

        if (BoxAvelable)
        {
            RectangleF box = GetBoxRect(windowWidth);
            g.FillRectangle(Brushes.Gold, box.X, box.Y, box.Width, box.Height);
            g.DrawRectangle(Pens.Black, box.X, box.Y, box.Width, box.Height);
        }
        for (int i = 0; i < Tanks.Length; i++)
        {
            if (HeavyOwner != i) continue;

            Tank t = Tanks[i];
            float cx = t.x + t.width / 2f;
            float cy = t.y - 30;
            float outerR = 9f;          // Size of the star points
            float innerR = outerR * 0.45f; // How deep the inner corners go

            PointF[] starPoints = new PointF[10];
            for (int k = 0; k < 10; k++)
            {
                double angle = -Math.PI / 2 + k * Math.PI / 5; // Starts pointing straight up
                float rad = (k % 2 == 0) ? outerR : innerR;
                starPoints[k] = new PointF(
                    cx + (float)(Math.Cos(angle) * rad),
                    cy + (float)(Math.Sin(angle) * rad)
                );
            }

            g.FillPolygon(Brushes.HotPink, starPoints);
            g.DrawPolygon(Pens.Black, starPoints);
        }
        if (Phase == Phase.Aiming || Phase == Phase.Charging)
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
        if (ExplosionTimer > 0)
        {
            float progress = 1f - ((float)ExplosionTimer / Setting.ExplosionDuration);
            float radius = progress * Setting.ExplosionRadius;
            int alpha = Math.Clamp((int)((1f - progress) * 255), 0, 255);

            using var brush = new SolidBrush(Color.FromArgb(alpha, Color.OrangeRed));
            g.FillEllipse(brush, FlashPositionx - radius, FlashPositiony - radius, radius * 2, radius * 2);
}
        if (Phase == Phase.GameOver)
        {
            using StringFormat center = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            using Font titleFont = new Font("Arial", 48, FontStyle.Bold);
            Rectangle titleBox = new Rectangle(0, windowHeight / 2 - 120, windowWidth, 80);
            g.DrawString("GAME OVER", titleFont, Brushes.Red, titleBox, center);

            using Font subFont = new Font("Arial", 24, FontStyle.Bold);
            Rectangle winnerBox = new Rectangle(0, windowHeight / 2 - 30, windowWidth, 50);
            g.DrawString("Player " + (Winner + 1) + " wins", subFont, Brushes.White, winnerBox, center);

            Rectangle restartBtn = GetRestartButton(windowWidth, windowHeight);
            g.FillRectangle(Brushes.DarkSlateGray, restartBtn);
            g.DrawRectangle(Pens.White, restartBtn);

            using Font btnFont = new Font("Arial", 16, FontStyle.Bold);
            g.DrawString(" Press R to Restart", btnFont, Brushes.White, restartBtn, center);
            }

            if (Paused)
            {
                using var overlayBrush = new SolidBrush(Color.FromArgb(150, Color.Black));
                g.FillRectangle(overlayBrush, 0, 0, windowWidth, windowHeight);

                using var centerFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                float centerX = windowWidth / 2f;
                float centerY = windowHeight / 2f;

                using var pauseTitleFont = new Font("Arial", 48, FontStyle.Bold);
                g.DrawString("PAUSED", pauseTitleFont, Brushes.White, centerX, centerY - 30, centerFormat);

                using var pauseSubFont = new Font("Arial", 18, FontStyle.Regular);
                g.DrawString("Esc - Resume", pauseSubFont, Brushes.LightGray, centerX, centerY + 35, centerFormat);
                g.DrawString("R - Restart", pauseSubFont, Brushes.LightGray, centerX, centerY + 65, centerFormat);
            }
        }
    

    void DrawHealthBar(Graphics g, Tank t, float x, float y)
    {
        float fraction = t.health / (float)Setting.StartHP;
        g.FillRectangle(Brushes.Gray, x, y, Setting.HealthBarWidth, Setting.HealthBarHeight);
        g.FillRectangle(Brushes.LimeGreen, x, y, Setting.HealthBarWidth * fraction, Setting.HealthBarHeight);
    }
}
