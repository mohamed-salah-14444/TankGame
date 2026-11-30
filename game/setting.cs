namespace TankGame;
static class Setting
{
    public const int StartHP = 100;
    public const double AngleSpeed = 1;
    public const int TankWidth = 40;
    public const int TankHeight = 20;
    public const int Speed = 5;
    public const int BarrelLength = 40;
    public const double ChargeRate = 0.25;
    public const int MaxCharge = 30;
    public const int MinCharge = 4;
    public const double Fuel = 60;
    public const double FuelPerTick = 0.3;

    public const double weight1 = 0.5;
    public const double weight2 = 0.75;
    public const float Bullet1Radius = 7f;
    public const float Bullet2Radius = 15f;
    public const int Crater1Radius = 30;
    public const int Crater2Radius = 30;
    public const int HitDamage = 34;
    public const int HeavyHitDamage = 68;
    public const int HeavyBoxHeight = 20;
    public const int HeavyBoxWidth = 40;









    public const int TiltReach = 40;
    public const double MaxTilt = 90;
    public const int BulletSubSteps = 4;
    public const int ExplosionRadius = 50;
    public const int ExplosionDuration = 20;
    
    
    
    
    
    
    public const int HealthBarWidth = 400;
    public const int HealthBarHeight = 40;
    public const int HealthBarMargin = 30;
    public const int RestartButtonWidth = 250;
    public const int RestartButtonHeight = 60;
    public const int MenuButtonWidth = 300;
    public const int MenuButtonHeight = 70;
    public const int MenuButtonGap = 25;

    public const string ComPort = "COM7";       // change to your ESP32's port (Device Manager)
    public const int BaudRate = 115200;         // must equal Serial.begin on the ESP32
    public const int SerialReadTimeoutMs = 20;  // how long one ReadLine may wait
    public const int JoystickCenter = 2048;     // stick at rest (12-bit ADC)
    public const int SignalTimeoutMs = 500;     // no good packet for this long = controller lost
    public const int ReconnectIntervalMs = 1000; // how often to try to open the port again
    public const int HudY = 20;                 // top of the phase / turn box
    public const int HudWidth = 360;
    public const int HudHeight = 80;
    public const int JoystickDeadZone = 600;    // how far from the centre before it counts as "pushed"


    public const int GrenadeCount = 5;
    public const int HeavyGrenadeCount = 3;
    public const int GrenadeDamage = 15;
    public const int HeavyGrenadeDamage = 34;
    public const float GrenadeRadius = 4f;
    public const int GrenadeCraterRadius = 8;
    public const int GrenadeExplosionRadius = 20;
    public const int GrenadeUpSpeed = 5;
    public const int GrenadeSpread = 2;
    public const int GrenadeDelayTicks = 50;



    
}
