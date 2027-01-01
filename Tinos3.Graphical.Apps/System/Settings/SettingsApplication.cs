using System.Drawing;
using Aura.UI.Components;
using Tinos3.Api.SysConfig;

namespace Tinos3.Graphical.Apps.System.Settings;

public sealed class SettingsApplication : GraphicalApplication
{
    private readonly GraphicalConfig _configuration = new();
    private Checkbox _graphicalModeCheckbox = null!;
    private Label _status = null!;

    public override string Name => "Settings";
    public override string Description => "Configure whether Tinos3 starts in graphical mode.";

    protected override ApplicationWindow CreateWindow()
    {
        _configuration.GetConfig(promptOnFirstRun: false);

        ApplicationWindow window = CreateCenteredWindow(Name, 520, 260);
        window.AddChild(new Label("Startup", Color.Black, 20, 42));
        window.AddChild(new Label("Choose whether the desktop or shell starts after boot.", Color.Black, 20, 76));

        _graphicalModeCheckbox = new Checkbox(
            "Start in graphical mode",
            Color.Black,
            20,
            116,
            _configuration.EnableGraphicalMode);
        _graphicalModeCheckbox.Changed = SaveGraphicalMode;
        window.AddChild(_graphicalModeCheckbox);

        _status = new Label("Changes are saved immediately and take effect after reboot.", Color.Black, 20, 164);
        window.AddChild(_status);
        return window;
    }

    private void SaveGraphicalMode()
    {
        bool previousValue = _configuration.EnableGraphicalMode;
        _configuration.EnableGraphicalMode = _graphicalModeCheckbox.Checked;

        if (!_configuration.SaveConfig())
        {
            _configuration.EnableGraphicalMode = previousValue;
            _graphicalModeCheckbox.Checked = previousValue;
            _status.Text = "Could not save the setting. Check the system configuration storage.";
            return;
        }

        _status.Text = (_configuration.EnableGraphicalMode
            ? "Graphical mode enabled"
            : "Graphical mode disabled") + ". This change takes effect after reboot.";
    }
}
