namespace TankGame;

public partial class Form1 : Form
{
    private readonly Image background;

    Tank tank1 = null!;
    Tank tank2 = null!;
    Game game = null!;

    bool upheld = false;
    bool downheld = false;
    bool fHeld = false;
    bool fPressed = false;

    bool rHeld = false;

    bool pauseWasDown = false;

    Menu menu = new Menu("TANK GAME",
        new[] { "Play", "Exit" },
        new[] { MenuChoice.Play, MenuChoice.Exit });
    Menu pauseMenu = new Menu("PAUSED",
        new[] { "Resume", "Restart", "Main Menu" },
        new[] { MenuChoice.Resume, MenuChoice.Restart, MenuChoice.MainMenu });
    JoystickInput joystick = new JoystickInput();
    KeyboardController keyboard = new KeyboardController();
    List<IController> controllers = new List<IController>();
    bool joyButtonWasDown = false;
    bool joyUpWasDown = false;
    bool joyDownWasDown = false;
    bool inMenu = true;
    bool upPressed = false;
    bool downPressed = false;
    bool enterPressed = false;
    bool mPressed = false;
    private const int GroundLevel = 680;
    private const int amplitude = 60;

    System.Windows.Forms.Timer gametimer = new System.Windows.Forms.Timer();
    System.Diagnostics.Stopwatch stepClock = new System.Diagnostics.Stopwatch();
    double leftoverMs = 0;
    bool fireQueued = false;
    bool pauseQueued = false;

    void StartNewGame()
    {
        double waves = Random.Shared.Next(4, 8);
        Ground.Initialize(ClientSize.Width, GroundLevel, amplitude, waves);

        tank1 = new Tank(100, 0, Setting.TankWidth, Setting.TankHeight, 0, Setting.StartHP, Color.Blue);
        tank2 = new Tank(1650, 0, Setting.TankWidth, Setting.TankHeight, 180, Setting.StartHP, Color.Red);

        game = new Game(tank1, tank2);
        leftoverMs = 0;
        fireQueued = false;
        pauseQueued = false;

        ReleaseKeys();
    }

    void ReleaseKeys()
    {
        keyboard.ReleaseAll();
        upheld = false;
        downheld = false;
        fHeld = false;
        rHeld = false;
    }

    public Form1()
    {
        InitializeComponent();
        DoubleBuffered = true;
        gametimer.Interval = Setting.StepMs;
        gametimer.Tick += GameTimer_Tick;
        ClientSize = new Size(1750, 800);

        Paint += Form1_Paint;
        KeyDown += Form1_KeyDown;
        KeyUp += Form1_KeyUp;
        Deactivate += (s, e) => ReleaseKeys();

        string path = Path.Combine(AppContext.BaseDirectory, "images", "background.jpg");
        background = Image.FromFile(path);

        controllers.Add(keyboard);
        controllers.Add(joystick);

        StartNewGame();
        joystick.Open();

        stepClock.Start();
        gametimer.Start();
        FormClosed += (s, e) => joystick.Close();  

    }
    void GameTimer_Tick(object? sender, EventArgs e)
    {
        double elapsedMs = stepClock.Elapsed.TotalMilliseconds;
        stepClock.Restart();
        joystick.Update();
        if (joystick.JustLost) game.EnterControllerLost();
        bool joyReleased = joyButtonWasDown && !joystick.Button;
        joyButtonWasDown = joystick.Button;
        bool joyUpPressed = joystick.Up && !joyUpWasDown;
        bool joyDownPressed = joystick.Down && !joyDownWasDown;
        joyUpWasDown = joystick.Up;
        joyDownWasDown = joystick.Down;
        bool pauseDown = controllers.Any(c => c.Pause);
        bool pausePressed = pauseDown && !pauseWasDown;
        pauseWasDown = pauseDown;
        if (inMenu)
        {
            MenuChoice choice = menu.Update(upPressed || joyUpPressed, downPressed || joyDownPressed, enterPressed || joyReleased);
            upPressed = false;
            downPressed = false;
            enterPressed = false;
            mPressed = false;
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
            leftoverMs = 0;
            Invalidate();
            return;
        }
        bool wasPaused = game.Phase == Phase.Paused;
        if (game.Phase == Phase.Aiming || game.Phase == Phase.Charging)
            fireQueued |= fPressed || joyReleased;
        pauseQueued |= pausePressed;
        leftoverMs += elapsedMs;
        int steps = 0;
        while (leftoverMs >= Setting.StepMs && steps < Setting.MaxStepsPerTick)
        {
            game.Update(controllers.Any(c => c.Left), controllers.Any(c => c.Right), controllers.Any(c => c.Up), controllers.Any(c => c.Down), controllers.Any(c => c.Fire), fireQueued, pauseQueued, ClientSize.Width, ClientSize.Height);
            fireQueued = false;
            pauseQueued = false;
            leftoverMs -= Setting.StepMs;
            steps++;
        }
        if (steps == Setting.MaxStepsPerTick)
            leftoverMs = 0;

        if (!wasPaused && game.Phase == Phase.Paused)
        {
            pauseMenu.Reset();
        }
        else if (wasPaused && game.Phase == Phase.Paused)
        {
            MenuChoice choice = pauseMenu.Update(upPressed || joyUpPressed, downPressed || joyDownPressed, enterPressed || joyReleased);
            if (choice == MenuChoice.Resume) game.TogglePause();
            else if (choice == MenuChoice.Restart) StartNewGame();
            else if (choice == MenuChoice.MainMenu) inMenu = true;
        }
        if (game.Phase == Phase.ControllerLost && joystick.State == LinkState.Connected && (joyReleased || enterPressed))
        {
            game.ResumeAfterControllerLost();
        }
        fPressed = false;
        enterPressed = false;
        upPressed = false;
        downPressed = false;
        if (rHeld && (game.Phase == Phase.GameOver || game.Phase == Phase.Paused || game.Phase == Phase.ControllerLost) || joyReleased && game.Phase == Phase.GameOver)    
        {
            StartNewGame();
        }
        if (mPressed && (game.Phase == Phase.GameOver || game.Phase == Phase.Paused || game.Phase == Phase.ControllerLost))      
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

        if (game.Phase == Phase.Paused)
            pauseMenu.Draw(e.Graphics, ClientSize.Width, ClientSize.Height);
    }

    void DrawFuelBar(Graphics g, Tank t)
    {
        float fraction = (float)(t.Fuel / Setting.Fuel);
        g.FillRectangle(Brushes.Gray, t.x, t.y - 12, t.width, 4);
        g.FillRectangle(Brushes.Gold, t.x, t.y - 12, t.width * fraction, 4);
    }
    void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        keyboard.SetKey(e.KeyCode, true);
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

        if (e.KeyCode == Keys.F)
        {
            if (!fHeld) fPressed = true;
            fHeld = true;
        }       
        if (e.KeyCode == Keys.R) rHeld = true;


    }
    void Form1_KeyUp(object? sender, KeyEventArgs e)
    {
        keyboard.SetKey(e.KeyCode, false);
        if (e.KeyCode == Keys.Up) upheld = false;
        if (e.KeyCode == Keys.Down) downheld = false;

        if (e.KeyCode == Keys.F) fHeld = false;
        if (e.KeyCode == Keys.R) rHeld = false;


    }


}