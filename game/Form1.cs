namespace TankGame;

public partial class Form1 : Form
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
    bool fPressed = false;

    bool rHeld = false;

    bool escHeld = false;
    bool escPressed = false;

    Menu menu = new Menu();
    bool inMenu = true;
    bool upPressed = false;
    bool downPressed = false;
    bool enterPressed = false;
    bool mPressed = false;
    private const int GroundLevel = 680;
    private const int amplitude = 60;

    System.Windows.Forms.Timer gametimer = new System.Windows.Forms.Timer();

    void StartNewGame()
    {
        double waves = Random.Shared.Next(4, 8);
        Ground.Initialize(ClientSize.Width, GroundLevel, amplitude, waves);

        tank1 = new Tank(100, 0, Setting.TankWidth, Setting.TankHeight, 0, Setting.StartHP, Color.Blue);
        tank2 = new Tank(1650, 0, Setting.TankWidth, Setting.TankHeight, 180, Setting.StartHP, Color.Red);

        game = new Game(tank1, tank2);

        leftheld = false;
        rightheld = false;
        upheld = false;
        downheld = false;
        spaceHeld = false;
        fHeld = false;
        rHeld = false;
    }

    public Form1()
    {
        InitializeComponent();
        DoubleBuffered = true;
        gametimer.Interval = 20;
        gametimer.Tick += GameTimer_Tick;
        ClientSize = new Size(1750, 800);

        Paint += Form1_Paint;
        KeyDown += Form1_KeyDown;
        KeyUp += Form1_KeyUp;

        string path = Path.Combine(AppContext.BaseDirectory, "images", "background.jpg");
        background = Image.FromFile(path);

        StartNewGame();

        gametimer.Start();

    }
    void GameTimer_Tick(object? sender, EventArgs e)
    {
        if (inMenu)
        {
            MenuChoice choice = menu.Update(upPressed, downPressed, enterPressed);
            upPressed = false;
            downPressed = false;
            enterPressed = false;
            mPressed = false;
            escPressed = false;
            fPressed = false;

            if (choice == MenuChoice.Play)
            {
                StartNewGame();
                inMenu = false;
            }
            else if (choice == MenuChoice.Exit)
            {
                Close();
                return;
            }
            Invalidate();
            return;
        }

        game.Update(leftheld, rightheld, upheld, downheld, spaceHeld, fPressed , escPressed, ClientSize.Width, ClientSize.Height);
        fPressed = false;
        escPressed = false;
        if (rHeld && (game.Phase == Phase.GameOver || game.Paused))
        {
            StartNewGame();
        }
        if (mPressed && (game.Phase == Phase.GameOver || game.Paused))
        {
            inMenu = true;
        }
        mPressed = false;
        Invalidate();
    }

    void Form1_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.DrawImage(background, 0, 0, ClientSize.Width, ClientSize.Height);
        if (inMenu)
        {
            menu.Draw(e.Graphics, ClientSize.Width, ClientSize.Height);
            return;
        }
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
    }
    void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Left) leftheld = true;
        if (e.KeyCode == Keys.Right) rightheld = true;
        if (e.KeyCode == Keys.Up)
        {
            if (!upheld) upPressed = true;
            upheld = true;
        }
        if (e.KeyCode == Keys.Down)
        {
            if (!downheld) downPressed = true;
            downheld = true;
        }
        if (e.KeyCode == Keys.Enter) enterPressed = true;
        if (e.KeyCode == Keys.M) mPressed = true;

        if (e.KeyCode == Keys.Space) spaceHeld = true;
        if (e.KeyCode == Keys.F)
        {
            if (!fHeld) fPressed = true;
            fHeld = true;
        }       
        if (e.KeyCode == Keys.R) rHeld = true;
        
        if (e.KeyCode == Keys.Escape)
        {
            if (!escHeld) escPressed = true;
            escHeld = true;
        }


    }
    void Form1_KeyUp(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Left) leftheld = false;
        if (e.KeyCode == Keys.Right) rightheld = false;
        if (e.KeyCode == Keys.Up) upheld = false;
        if (e.KeyCode == Keys.Down) downheld = false;

        if (e.KeyCode == Keys.Space) spaceHeld = false;
        if (e.KeyCode == Keys.F) fHeld = false;
        if (e.KeyCode == Keys.R) rHeld = false;
        if (e.KeyCode == Keys.Escape) escHeld = false;


    }


}