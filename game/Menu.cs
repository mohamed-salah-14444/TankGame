namespace TankGame;

enum MenuChoice { None, Play, Exit, Resume, Restart, MainMenu }

class Menu
{
    // One class, two menus: the start menu and the pause menu are both a Menu with different items.
    readonly string title;
    readonly string[] items;
    readonly MenuChoice[] choices;

    int selected = 0;

    public Menu(string title, string[] items, MenuChoice[] choices)
    {
        this.title = title;
        this.items = items;
        this.choices = choices;
    }

    // Put the highlight back on the first item (used each time the pause menu opens)
    public void Reset() => selected = 0;

    // up / down / enter are one-tick "just pressed" flags from the form.
    public MenuChoice Update(bool up, bool down, bool enter)
    {
        if (up) selected = (selected - 1 + items.Length) % items.Length;
        if (down) selected = (selected + 1) % items.Length;
        if (enter) return choices[selected];
        return MenuChoice.None;
    }

    Rectangle GetButtonRect(int index, int windowWidth, int windowHeight)
    {
        int x = (windowWidth - Setting.MenuButtonWidth) / 2;
        int y = windowHeight / 2 + index * (Setting.MenuButtonHeight + Setting.MenuButtonGap);
        return new Rectangle(x, y, Setting.MenuButtonWidth, Setting.MenuButtonHeight);
    }

    public void Draw(Graphics g, int windowWidth, int windowHeight)
    {
        using var overlay = new SolidBrush(Color.FromArgb(120, Color.Black));
        g.FillRectangle(overlay, 0, 0, windowWidth, windowHeight);

        using var center = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        using Font titleFont = new Font("Arial", 72, FontStyle.Bold);
        Rectangle titleBox = new Rectangle(0, windowHeight / 2 - 250, windowWidth, 120);
        g.DrawString(title, titleFont, Brushes.White, titleBox, center);

        using Font btnFont = new Font("Arial", 24, FontStyle.Bold);
        for (int i = 0; i < items.Length; i++)
        {
            Rectangle r = GetButtonRect(i, windowWidth, windowHeight);
            bool isSelected = i == selected;

            g.FillRectangle(isSelected ? Brushes.DarkOrange : Brushes.DarkSlateGray, r);
            g.DrawRectangle(isSelected ? Pens.Gold : Pens.White, r);
            g.DrawString(items[i], btnFont, Brushes.White, r, center);
        }

        using Font hintFont = new Font("Arial", 14, FontStyle.Regular);
        Rectangle hintBox = new Rectangle(0, windowHeight - 80, windowWidth, 40);
        g.DrawString("Up / Down - Move    Enter / Stick button - Select", hintFont, Brushes.LightGray, hintBox, center);
    }
}
