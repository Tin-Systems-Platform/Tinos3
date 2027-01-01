using System.Drawing;
using Aura.UI.Components;
using Cosmos.Kernel.System;
using Tinos3.Api.Utilities;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Apps.System.PowerManagement;

public sealed class PowerManagementApplication : GraphicalApplication
{
    public override string Name => "Power Management";
    public override string Description => "Shut down, restart, or halt Tinos3.";

    protected override ApplicationWindow CreateWindow()
    {
        ApplicationWindow window = CreateCenteredWindow(Name, 420, 350);
        window.AddChild(new Label("Select a power option:", Color.Black, 20, 38));

        var shutdownButton = new Button("Shutdown", 20, 88, 160, 44);
        var restartButton = new Button("Restart", 20, 142, 160, 44);
        var haltButton = new Button("Halt", 20, 196, 160, 44);
        var panicButton = new Button("Panic", 20, 250, 160, 44);

        shutdownButton.Click = () => Power.Shutdown();
        restartButton.Click = () => Power.Reboot();
        haltButton.Click = () => Power.Halt();
        panicButton.Click = () => PanicHandler.Panic("Intentional panic");

        window.AddChild(shutdownButton);
        window.AddChild(restartButton);
        window.AddChild(haltButton);
        window.AddChild(panicButton);
        return window;
    }
}
