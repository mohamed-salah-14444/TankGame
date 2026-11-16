namespace TankGame;

public partial class Form1:Form
{
    private readonly Image background;

    Tank tank1 = null!;
    Tank tank2 = null!;
    Game game = null!;

    bool leftheld = false;
    bool rightheld = false;
    bool upheld = false;
    bool downheld = false;
    bool spaceHeld = false;
    bool fHeld = false;

    private const int GroundLevel = 680;
    private const int amplitude = 40;
    private readonly double Waves = Random.Shared.Next(4, 8);

    System.Windows.Forms.Timer gametimer = new System.Windows.Forms.Timer();
    public Form1()
    {
        InitializeComponent();
        DoubleBuffered = true;
        gametimer.Interval = 20;
        gametimer.Tick += GameTimer_Tick;
        ClientSize = new Size(1750, 800);
        Ground.Initialize(ClientSize.Width, GroundLevel, amplitude, Waves);
        tank1 = new Tank(100, 0, Setting.TankWidth, Setting.TankHeight, 0, Setting.StartHP, Color.Blue);
        tank2 = new Tank(1650, 0, Setting.TankWidth, Setting.TankHeight, 180, Setting.StartHP, Color.Red);
        game = new Game(tank1, tank2);
        
        Paint += Form1_Paint;
        KeyDown += Form1_KeyDown;
        KeyUp += Form1_KeyUp;
        string path = Path.Combine(AppContext.BaseDirectory, "images", "background.jpg");
        background = Image.FromFile(path);
        gametimer.Start ();

    }
     void GameTimer_Tick(object? sender, EventArgs e)
{
    game.Update(leftheld, rightheld, upheld, downheld, spaceHeld, fHeld, ClientSize.Width, ClientSize.Height);
    Invalidate();
}

void Form1_Paint(object? sender, PaintEventArgs e)
{
    e.Graphics.DrawImage(background, 0, 0, ClientSize.Width, ClientSize.Height);
    Ground.Draw(e.Graphics, ClientSize.Height);
    game.Draw(e.Graphics, ClientSize.Width, ClientSize.Height);

    foreach (var tank in game.Tanks)
        DrawFuelBar(e.Graphics, tank);
}

void DrawFuelBar(Graphics g, Tank t)
{
    float fraction = (float)(t.Fuel / Setting.Fuel);
    g.FillRectangle(Brushes.Gray, t.x, t.y - 12, t.width, 4);
    g.FillRectangle(Brushes.Gold, t.x, t.y - 12, t.width * fraction, 4);
}    void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Left) leftheld = true;
        if (e.KeyCode == Keys.Right) rightheld = true;
        if (e.KeyCode == Keys.Up) upheld = true;
        if (e.KeyCode == Keys.Down) downheld = true;

        if (e.KeyCode == Keys.Space) spaceHeld = true;
        if (e.KeyCode == Keys.F) fHeld = true;

    }
        void Form1_KeyUp(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Left) leftheld = false;
        if (e.KeyCode == Keys.Right) rightheld = false;
        if (e.KeyCode == Keys.Up) upheld = false;
        if (e.KeyCode == Keys.Down) downheld = false;

        if (e.KeyCode == Keys.Space) spaceHeld = false;
        if (e.KeyCode == Keys.F) fHeld = false;


    }
     

}