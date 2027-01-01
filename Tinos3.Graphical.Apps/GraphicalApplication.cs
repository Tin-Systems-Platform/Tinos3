using Aura.UI;
using Aura.UI.Components;
using Tinos3.Api.Packaging;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Apps;

public abstract class GraphicalApplication : IApplication
{
    protected ApplicationWindow? AppWindow { get; private set; }

    public abstract string Name { get; }
    public abstract string Description { get; }
    public string Version => "1.0.0";
    public bool IsRunning { get; private set; }
    public bool IsInitialized { get; private set; }
    public bool IsStopped { get; private set; }
    public bool HasGraphicalContent => true;

    public void Initialize()
    {
        if (IsInitialized)
        {
            return;
        }

        AppWindow = CreateWindow();
        AppWindow.Close.Click = Stop;
        AppWindow.Visible = false;
        IsInitialized = true;
        IsStopped = false;
    }

    public void Run()
    {
        if (!IsInitialized)
        {
            Initialize();
        }

        AppWindow!.Visible = true;
        Gui.Windows.BringToFront(AppWindow);
        IsRunning = true;
        IsStopped = false;
    }

    public void Stop()
    {
        if (AppWindow != null)
        {
            AppWindow.Visible = false;
        }

        IsRunning = false;
        IsStopped = true;
    }

    protected abstract ApplicationWindow CreateWindow();

    protected static ApplicationWindow CreateCenteredWindow(string title, int preferredWidth, int preferredHeight)
    {
        int width = Math.Min(preferredWidth, Math.Max(1, Gui.ScreenWidth - 32));
        int height = Math.Min(preferredHeight, Math.Max(1, Gui.ScreenHeight - 64));
        int x = Math.Max(0, (Gui.ScreenWidth - width) / 2);
        int y = Math.Max(0, (Gui.ScreenHeight - height) / 2 - 20);
        return new ApplicationWindow(title, x, y, width, height);
    }
}

public sealed class ApplicationWindow : Window
{
    public ApplicationWindow(string title, int x, int y, int width, int height)
        : base(title, x, y, width, height)
    {
        if (TopBar != null)
        {
            TopBar.SetSize(TopBar.Width, Gui.Font.Height + 6);

            if (Close != null)
            {
                Close.Y = TopBar.Y + (TopBar.Height - Close.Height) / 2;
            }

            if (Minimize != null)
            {
                Minimize.Y = TopBar.Y + (TopBar.Height - Minimize.Height) / 2;
            }
        }
    }

    public override void Draw()
    {
        base.Draw();
        SaveCacheBuffer();
    }
}
