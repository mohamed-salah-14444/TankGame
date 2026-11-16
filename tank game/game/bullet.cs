namespace TankGame;
 public static class Bullet
{
    /*
    int ammo1 = 5;
    int ammo2 = 5;
    double bulletdamage = 33.4;
    bool bullet1fired = false;
    bool bullet2fired = false;
    bool doubleBullet1 = false;
    bool doubleBullet2 = false;
    */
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
            vy += gravity; // Pull downward

            points.Add(new PointF((float)x, (float)y));

            // Stop if ground level is reached or breached
            if (x >= 0 && x < windowWidth && y >= Ground.GetHeight((int)x))
                break;
        }
    return points;
    }
}