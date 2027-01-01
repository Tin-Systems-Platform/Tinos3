using System.Drawing;
using Aura.UI.Components;
using Tinos3.Api.Utilities;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Apps.System.About;

public sealed class AboutApplication : GraphicalApplication
{
    public override string Name => "About Tinos3";
    public override string Description => "Show version and license information.";

    protected override ApplicationWindow CreateWindow()
    {
        ApplicationWindow window = CreateCenteredWindow(Name, 600, 300);
        window.AddChild(new Label("Tinos3 OS\nVersion: " + TVersion.GetTinosVersion()
            + "\nDeveloped by: randomusert and contributors", Color.Black, 20, 42));
        window.AddChild(new Label("License: MIT License", Color.Black, 20, 174));
        return window;
    }
}
