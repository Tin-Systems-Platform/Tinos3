using System.Drawing;
using Aura.UI;
using Aura.UI.Components;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Apps.System.Run;

public sealed class RunApplication : GraphicalApplication
{
    private TextBox _input = null!;
    private Label _status = null!;

    public Action<string>? ScriptRunner { get; set; }

    public override string Name => "Run";
    public override string Description => "Open a bundled app or run a command.";

    public void RunScript(string path)
    {
        ScriptRunner?.Invoke("run " + path);
    }

    protected override ApplicationWindow CreateWindow()
    {
        ApplicationWindow window = CreateCenteredWindow(Name, 460, 220);
        _input = new TextBox(20, 54, 300, Gui.Font.Height + 12);
        _status = new Label("Enter an app name or command.", Color.Black, 20, 112);
        var runButton = new Button("Run", 332, 54, 86, Gui.Font.Height + 12);

        runButton.Click = ExecuteCommand;
        _input.Enter = ExecuteCommand;
        window.AddChild(_input);
        window.AddChild(runButton);
        window.AddChild(_status);
        return window;
    }

    private void ExecuteCommand()
    {
        string command = _input.Text.Trim();
        if (command.Length == 0)
        {
            return;
        }

        try
        {
            ScriptRunner?.Invoke(command);
            _status.Text = "Command sent: " + command;
        }
        catch (Exception exception)
        {
            _status.Text = "Command failed: " + exception.Message;
        }

        _input.Text = string.Empty;
        _input.MarkDirty();
    }
}
