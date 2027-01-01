using System;
using System.Drawing;
using Aura.UI;
using Aura.UI.Components;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Apps.Clock;

public sealed class ClockApplication : GraphicalApplication
{
    public override string Name => "Clock";
    public override string Description => "Show the current time and date.";

    protected override ApplicationWindow CreateWindow()
    {
        ApplicationWindow window = CreateCenteredWindow(Name, 340, 220);
        window.AddChild(new ClockDisplay(24, 48));
        return window;
    }

    private sealed class ClockDisplay : Label
    {
        private DateTime _lastUpdate;

        public ClockDisplay(int x, int y) : base(Format(DateTime.Now), Color.Black, x, y)
        {
            _lastUpdate = DateTime.Now;
        }

        public override void Update()
        {
            base.Update();
            DateTime now = DateTime.Now;
            if (now.Second != _lastUpdate.Second || now.Minute != _lastUpdate.Minute
                || now.Hour != _lastUpdate.Hour || now.Day != _lastUpdate.Day)
            {
                Text = Format(now);
                _lastUpdate = now;
            }
        }

        private static string Format(DateTime time)
        {
            return "Time: " + time.ToString("HH:mm:ss") + "\nDate: " + time.ToString("yyyy-MM-dd");
        }
    }
}
