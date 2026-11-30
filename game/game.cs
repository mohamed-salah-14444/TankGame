namespace TankGame;
enum Phase { Aiming, Charging, InFlight, Grenades, Paused, ControllerLost, GameOver }

class Game
{
    public Tank[] Tanks { get; }
    public Bullet Bullet { get; } = new Bullet();
    public int CurrentTank { get; private set; }
    public Phase Phase { get; private set; } = Phase.Aiming;
    public double Power { get; private set; } = Setting.MinCharge;
    public int powerDirection = 1;
    public int Winner { get; private set; }
    List<Flash> flashes = new List<Flash>();
    public int HeavyOwner { get; private set; } = -1;
    public bool CurrentBulletHeavy ;
    public bool BoxAvelable { get; private set; } = true;
    List<Grenade> grenades = new List<Grenade>();
    public bool grenadesWaiting{ get; private set; }

    public int grenadeDelay { get; private set; }

    public int grenadeSpawnX { get; private set; }
    public int grenadeSpawnY { get; private set; }
    public bool grenadeSpawnHeavy { get; private set; }



    public Tank Active => Tanks[CurrentTank];


    Phase phaseBeforePause = Phase.Aiming;  

    public Phase PlayPhase => (Phase == Phase.Paused || Phase == Phase.ControllerLost) ? phaseBeforePause : Phase;

    void ChangeState(Phase next)
    {
        if (next == Phase) return;
        System.Diagnostics.Debug.WriteLine($"{Phase} -> {next}");
        Phase = next;
    }

    public void TogglePause()
    {
        if (Phase == Phase.Paused)
        {
            ChangeState(phaseBeforePause);
        }
        else if (Phase != Phase.GameOver  && Phase != Phase.ControllerLost)
        {
            phaseBeforePause = Phase;
            ChangeState(Phase.Paused);
        }
    }

    // ---- Controller-lost skeleton (fill in the TODOs) ----
    public void EnterControllerLost()
    {
        if (Phase == Phase.GameOver || Phase == Phase.ControllerLost)
            return;
        if (Phase != Phase.Paused)
            phaseBeforePause = Phase;
        ChangeState(Phase.ControllerLost);
    }

    public void ResumeAfterControllerLost()
    {
        if (Phase != Phase.ControllerLost) return;
        ChangeState(phaseBeforePause);
    }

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

    public void SpawnGrenades(int x, int y, bool heavy)
    {
        int count = heavy ? Setting.HeavyGrenadeCount : Setting.GrenadeCount;
        for (int i = 0; i < count; i++)
        {
            double vx = (i - (count - 1) / 2.0) * Setting.GrenadeSpread;
            double vy = -Setting.GrenadeUpSpeed;
            grenades.Add(new Grenade(x, y, vx, vy));
        }

    }


public void Update(bool left, bool right, bool up, bool down, bool space, bool F, bool esc, int windowWidth, int windowHeight)
{
    if (Phase != Phase.GameOver && esc)
        {
            TogglePause();
        }
    if (Phase == Phase.Paused) return;

    foreach (var flash in flashes) flash.Update();
    flashes.RemoveAll(f => f.Done);
    if (Phase == Phase.GameOver) return;
    if (Phase == Phase.Aiming || Phase == Phase.Charging)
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
        ChangeState (space ? Phase.Charging : Phase.Aiming);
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

    if ((Phase == Phase.Aiming || Phase == Phase.Charging) && F)
    {
        CurrentBulletHeavy = (HeavyOwner == CurrentTank);

        Bullet.Fire(Active.GetBarrelTip(), Active.angle, Power, CurrentBulletHeavy);
        ChangeState(Phase.InFlight);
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
                    ChangeState(Phase.GameOver);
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
            {
                Explode((int)Bullet.ImpactPoint.X, (int)Bullet.ImpactPoint.Y, CurrentBulletHeavy ? Setting.Crater2Radius : Setting.Crater1Radius);
                grenadeSpawnX = (int)Bullet.ImpactPoint.X;
                grenadeSpawnY = (int)Bullet.ImpactPoint.Y;
                grenadeSpawnHeavy = CurrentBulletHeavy;

                grenadeDelay = Setting.ExplosionDuration + Setting.GrenadeDelayTicks;
                grenadesWaiting = true;

                ChangeState(Phase.Grenades);
            }
            else
            {
                EndTurn();
            }
        }
    }
        if (Phase == Phase.Grenades)
        {
            if (grenadesWaiting && grenadeDelay > 0)
            {
                    grenadeDelay--;
                if (grenadeDelay <= 0) 
                {
                    SpawnGrenades(grenadeSpawnX, grenadeSpawnY, grenadeSpawnHeavy);
                    grenadesWaiting = false;    
                }
            }
            foreach (var grenade in grenades)
            {
                grenade.Update(windowWidth, windowHeight);
            }
            foreach (var grenade in grenades)
                {
                    if (!grenade.Active) continue;

                    var grenadeRect = new RectangleF(
                        (float)(grenade.X - Setting.GrenadeRadius),
                        (float)(grenade.Y - Setting.GrenadeRadius),
                        Setting.GrenadeRadius * 2,
                        Setting.GrenadeRadius * 2);
                    for (int i = 0; i < Tanks.Length; i++)
                    {
                        var tank = Tanks[i];
                        var tankRect = new RectangleF(tank.x, tank.y, tank.width, tank.height);

                        if (grenadeRect.IntersectsWith(tankRect))
                        {
                            Explode((int)grenade.X, (int)grenade.Y, Setting.GrenadeCraterRadius, Setting.GrenadeExplosionRadius);
                            bool dead =(tank.TakeDamage(grenadeSpawnHeavy ? Setting.HeavyGrenadeDamage : Setting.GrenadeDamage));
                            grenade.Kill();
                            if (dead)
                            {
                                Winner = 1 - i;
                                ChangeState(Phase.GameOver);
                                return;
                            }
                            break;   

                        }
                    
                    }
                }

            foreach (var grenade in grenades)
            {
                if (!grenade.HitGround) continue;
                Explode((int)grenade.X, (int)grenade.Y, Setting.GrenadeCraterRadius, Setting.GrenadeExplosionRadius);
            }

            grenades.RemoveAll(g => !g.Active);

            if (!grenadesWaiting && grenades.Count == 0)
                EndTurn();
        

        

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
        ChangeState(Phase.Aiming);
        grenades.Clear();
        grenadesWaiting = false;
    }
    void Explode(int x, int y, int craterRadius, int flashRadius = Setting.ExplosionRadius)
    {
        flashes.Add(new Flash(x, y, flashRadius));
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
            float outerR = 9f;          
            float innerR = outerR * 0.45f; 

            PointF[] starPoints = new PointF[10];
            for (int k = 0; k < 10; k++)
            {
                double angle = -Math.PI / 2 + k * Math.PI / 5;
                float rad = (k % 2 == 0) ? outerR : innerR;
                starPoints[k] = new PointF(
                    cx + (float)(Math.Cos(angle) * rad),
                    cy + (float)(Math.Sin(angle) * rad)
                );
            }

            g.FillPolygon(Brushes.HotPink, starPoints);
            g.DrawPolygon(Pens.Black, starPoints);
        }
        if (PlayPhase == Phase.Aiming || PlayPhase == Phase.Charging)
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

        if (PlayPhase == Phase.InFlight)
            Bullet.Draw(g);

        foreach (var grenade in grenades)
            grenade.Draw(g);

        float barY = Setting.HealthBarMargin;
        DrawHealthBar(g, Tanks[0], Setting.HealthBarMargin, barY);
        DrawHealthBar(g, Tanks[1], windowWidth - Setting.HealthBarMargin - Setting.HealthBarWidth, barY);
        DrawHud(g, windowWidth);
        foreach (var flash in flashes) flash.Draw(g);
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

            Rectangle menuHintBox = new Rectangle(0, restartBtn.Bottom + 10, windowWidth, 40);
            g.DrawString("M - Main Menu", btnFont, Brushes.LightGray, menuHintBox, center);
            }

            // PAUSED is drawn by Form1 as a Menu (pauseMenu), so it can be used with the joystick
            if (Phase == Phase.ControllerLost)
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

                using var controllerLostTitleFont = new Font("Arial", 48, FontStyle.Bold);
                g.DrawString("CONTROLLER LOST", controllerLostTitleFont, Brushes.White, centerX, centerY - 30, centerFormat);

                using var controllerLostSubFont = new Font("Arial", 18, FontStyle.Regular);
                g.DrawString("Reconnect, then press button or Enter to continue", controllerLostSubFont, Brushes.LightGray, centerX, centerY + 5, centerFormat);

                g.DrawString("R - Restart", controllerLostSubFont, Brushes.LightGray, centerX, centerY + 35, centerFormat);
                g.DrawString("M - Main Menu", controllerLostSubFont, Brushes.LightGray, centerX, centerY + 65, centerFormat);
            }
        }


    string PhaseText(Phase p)
    {
        switch (p)
        {
            case Phase.Aiming:
                return "AIMING";
            case Phase.Charging:
                return "CHARGING";
            case Phase.InFlight:
                return "SHOT IN FLIGHT";
            case Phase.Grenades:
                return "GRENADES";
            case Phase.Paused:
                return "PAUSED";
            case Phase.ControllerLost:
                return "CONTROLLER LOST";
            case Phase.GameOver:
                return "GAME OVER";
            default:
                return "";
        }
    }

    Color PhaseColor(Phase p)
    {
        switch (p)
        {
            case Phase.Aiming:
                return Color.LimeGreen;
            case Phase.Charging:
                return Color.Orange;
            case Phase.InFlight:
            case Phase.Grenades:
                return Color.LightGray;
            case Phase.Paused:
                return Color.Yellow;
            case Phase.ControllerLost:
            case Phase.GameOver:
                return Color.Red;
            default:
                return Color.White;
        }
    }

    void DrawHud(Graphics g, int windowWidth)
    {
        Rectangle box = new Rectangle((windowWidth - Setting.HudWidth) / 2, Setting.HudY, Setting.HudWidth, Setting.HudHeight);

        using var boxBrush = new SolidBrush(Color.FromArgb(150, Color.Black));
        g.FillRectangle(boxBrush, box);

        using var stripBrush = new SolidBrush(Active.bodyColor);
        g.FillRectangle(stripBrush, box.X, box.Y, 10, box.Height);

        using var center = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        using Font turnFont = new Font("Arial", 18, FontStyle.Bold);
        using Font phaseFont = new Font("Arial", 16, FontStyle.Bold);

        Rectangle line1 = new Rectangle(box.X, box.Y + 5, box.Width, box.Height / 2 - 5);
        Rectangle line2 = new Rectangle(box.X, box.Y + box.Height / 2, box.Width, box.Height / 2 - 5);

        g.DrawString("PLAYER " + (CurrentTank + 1) + "'S TURN", turnFont, Brushes.White, line1, center);

        using var phaseBrush = new SolidBrush(PhaseColor(Phase));
        g.DrawString(PhaseText(Phase), phaseFont, phaseBrush, line2, center);
    }

    void DrawHealthBar(Graphics g, Tank t, float x, float y)
    {
        float fraction = t.health / (float)Setting.StartHP;
        g.FillRectangle(Brushes.Gray, x, y, Setting.HealthBarWidth, Setting.HealthBarHeight);
        g.FillRectangle(Brushes.LimeGreen, x, y, Setting.HealthBarWidth * fraction, Setting.HealthBarHeight);
    }
}
