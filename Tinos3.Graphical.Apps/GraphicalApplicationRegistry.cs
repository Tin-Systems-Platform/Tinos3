using Tinos3.Api.Packaging;
using Tinos3.Graphical.Apps.Clock;
using Tinos3.Graphical.Apps.System.About;
using Tinos3.Graphical.Apps.System.Calc;
using Tinos3.Graphical.Apps.System.DiskManager;
using Tinos3.Graphical.Apps.System.FileExplorer;
using Tinos3.Graphical.Apps.System.Notepad;
using Tinos3.Graphical.Apps.System.PowerManagement;
using Tinos3.Graphical.Apps.System.Run;
using Tinos3.Graphical.Apps.System.Settings;
using Tinos3.Graphical.Apps.System.Terminal;
using Tinos3.Graphical.Apps.System.Info;

namespace Tinos3.Graphical.Apps;

public static class GraphicalApplicationRegistry
{
    private static readonly IApplication[] s_applications =
    {
        new ClockApplication(),
        new AboutApplication(),
        new PowerManagementApplication(),
        new RunApplication(),
        new TerminalApplication(),
        new CalculatorApplication(),
        new NotepadApplication(),
        new FileExplorerApplication(),
        new DiskManagerApplication(),
        new SettingsApplication(),
        new SystemInfoApplication(),
    };

    public static IApplication[] CreateDefaultApplications()
    {
        return (IApplication[])s_applications.Clone();
    }

    public static IApplication? Find(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        foreach (IApplication application in s_applications)
        {
            if (string.Equals(application.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return application;
            }
        }

        return null;
    }

    public static void SetScriptRunner(Action<string> scriptRunner)
    {
        if (Find("Run") is RunApplication runApplication)
        {
            runApplication.ScriptRunner = scriptRunner;
        }
    }

    public static void SetTerminalCommandRunner(Func<string, string> commandRunner)
    {
        if (Find("Terminal") is TerminalApplication terminalApplication)
        {
            terminalApplication.CommandRunner = commandRunner;
        }
    }
}
