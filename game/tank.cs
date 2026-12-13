namespace TankGame;  
 class Tank
{  
    public int x { get; private set; }
    public int y { get; private set; }
    public int width { get; }
    public int height { get; }
    public double angle { get; private set; }
    public int health { get; private set; }
    public Color bodyColor { get;  }
    public double Fuel { get; private set; }
    public double Tilt { get; private set; }
    public int middleX => x + width / 2;

    public Tank(int x, int y, int width, int height, double startangle, int health, Color bodyColor)
    {

        this.x = x;
        this.y = y;
        this.width = width;
        this.height = height;
        this.angle = startangle;
        this.health = health;
        this.bodyColor = bodyColor;
        this.Fuel = Setting.Fuel;
        UpdateY();
    }

    public void UpdateY()
    {
        y = Ground.GetHeight(x + width / 2) - height;
        int leftY  = Ground.GetHeight(middleX - Setting.TiltReach);
        int rightY = Ground.GetHeight(middleX + Setting.TiltReach);

        Tilt = Math.Atan2(rightY - leftY, 2 * Setting.TiltReach) * 180.0 / Math.PI;
        Tilt = Math.Clamp(Tilt, -Setting.MaxTilt, Setting.MaxTilt);
    }
    public PointF Rotate(double localX, double localY)
    {
    double rad = Tilt * Math.PI / 180.0;
    double cos = Math.Cos(rad);
    double sin = Math.Sin(rad);

    double rotatedX = localX * cos - localY * sin;
    double rotatedY = localX * sin + localY * cos;

    float baseX = x + width / 2f;
    float baseY = Ground.GetHeight(x + width / 2);

    return new PointF(baseX + (float)rotatedX, baseY + (float)rotatedY);
    
    }

    public PointF GetBarrelTip()
    {
        
        PointF pivot = GetPivot();
        double rad = angle * Math.PI / 180;
        return new PointF(
            pivot.X + (float)(Setting.BarrelLength * Math.Cos(rad)),
            pivot.Y - (float)(Setting.BarrelLength * Math.Sin(rad)));
    }   
    
        public PointF GetPivot()
    {
        return Rotate(0, -height);
    }

        public void ChangeAngle(double delta)
    {
        angle = Math.Clamp(angle + delta, 0, 180);
    }

    public void Draw(Graphics g)
    {
        PointF[] corners =
    {
        Rotate(-width / 2.0, 0),      
        Rotate( width / 2.0, 0),        
        Rotate( width / 2.0, -height),  
        Rotate(-width / 2.0, -height)   
    };
        using var brush = new SolidBrush(bodyColor);
        g.FillPolygon(brush, corners);

        PointF pivot = GetPivot();
        PointF tip = GetBarrelTip();
        using var pen = new Pen(Color.DarkGreen, 4);
        g.DrawLine(pen, pivot, tip);
    }

    public bool TakeDamage(int amount)
    {
        health = Math.Max(0, health - amount);
        return health == 0;
    }

    public void Move(int direction, int windowWidth)
    {
    if (Fuel <= 0) return;

    x = Math.Clamp(x + direction * Setting.Speed, 0, windowWidth - width);
    Fuel = Math.Max(0, Fuel - Setting.FuelPerTick);

    }

    public void MoveBack(int previousX)
    {
        x = previousX;
    }


        
}