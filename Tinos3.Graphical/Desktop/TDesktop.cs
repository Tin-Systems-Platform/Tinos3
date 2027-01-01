using System;
using System.Drawing;
using System.IO;
using Aura.UI;
using Aura.UI.Components;
using Cosmos.Executable.Lua;
using Cosmos.Kernel.System;
using Tinos3.Api.Packaging;
using Tinos3.Graphical.Apps;
using Tinos3.Api.Utilities;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Desktop
{
    /// <summary>
    /// The retained Aura.UI components that make up the Tinos3 desktop.
    /// </summary>
    public sealed class TDesktop
    {
        private readonly Panel _startMenu;
        private readonly Label _clock;
        private readonly IApplication[] _applications;
        private readonly Action<LuaInterpreter> _luaApiRegistrar;
        private DateTime _lastClockUpdate;

        public Taskbar Taskbar { get; }

        public TDesktop(Func<string, string> terminalCommandRunner, Action<LuaInterpreter> luaApiRegistrar)
        {
            _luaApiRegistrar = luaApiRegistrar ?? throw new ArgumentNullException(nameof(luaApiRegistrar));
            if (!Gui.IsInitialized)
            {
                throw new InvalidOperationException("Initialize Aura.UI before creating the desktop.");
            }

            int screenWidth = Gui.ScreenWidth;
            int screenHeight = Gui.ScreenHeight;
            int taskbarHeight = Math.Min(Taskbar.TaskbarHeight, screenHeight);

            var background = new Panel(Color.FromArgb(31, 57, 82), 0, 0, screenWidth, screenHeight);
            var title = new Label("Tinos3", Color.White, 24, 24);
            var subtitle = new Label("A desktop powered by Aura.UI", Color.LightGray, 24, 24 + Gui.Font.Height + 8);
            background.AddChild(title);
            background.AddChild(subtitle);

            Taskbar = new Taskbar(Color.FromArgb(24, 29, 37), 0, screenHeight - taskbarHeight, screenWidth, taskbarHeight);
            _clock = new Label(DateTime.Now.ToString("HH:mm"), Color.White, Math.Max(0, screenWidth - 80),
                Math.Max(0, (taskbarHeight - Gui.Font.Height) / 2));
            Taskbar.AddChild(_clock);

            int menuWidth = Math.Min(280, screenWidth);
            _applications = GraphicalApplicationRegistry.CreateDefaultApplications();
            int desiredMenuHeight = 40 + _applications.Length * 42 + 20;
            int menuHeight = Math.Min(desiredMenuHeight, Math.Max(0, screenHeight - taskbarHeight));
            _startMenu = new CachedPanel(Color.FromArgb(42, 49, 61), 0,
                screenHeight - taskbarHeight - menuHeight, menuWidth, menuHeight);
            _startMenu.Borders = true;

            var menuTitle = new Label("Applications", Color.White, 16, 12);
            _startMenu.AddChild(menuTitle);
            GraphicalApplicationRegistry.SetScriptRunner(ExecuteRunCommand);
            GraphicalApplicationRegistry.SetTerminalCommandRunner(terminalCommandRunner);
            for (int i = 0; i < _applications.Length; i++)
            {
                IApplication application = _applications[i];
                var appButton = new Button(application.Name, 16, 48 + i * 42, menuWidth - 32, 34)
                {
                    TextAlignStyle = Button.TextAlign.Left
                };
                appButton.Click = () =>
                {
                    application.Run();
                    _startMenu.Visible = false;
                };
                _startMenu.AddChild(appButton);
            }

            // Hide after adding children so Aura.UI excludes their hitboxes too.
            _startMenu.Visible = false;

            Taskbar.StartButton.Click = ToggleStartMenu;
            ((TWindowManager)Gui.Windows).SetDesktopLayers(Taskbar, _startMenu);
            _lastClockUpdate = DateTime.Now;
        }

        /// <summary>
        /// Updates time-dependent desktop controls. Call once per frame before drawing Aura.UI.
        /// </summary>
        public void Update()
        {
            DateTime now = DateTime.Now;
            if (now.Minute != _lastClockUpdate.Minute || now.Hour != _lastClockUpdate.Hour)
            {
                _clock.Text = now.ToString("HH:mm");
                _lastClockUpdate = now;
            }
        }

        private void ToggleStartMenu()
        {
            _startMenu.Visible = !_startMenu.Visible;
        }

        private void ExecuteRunCommand(string rawCommand)
        {
            if (string.IsNullOrWhiteSpace(rawCommand))
            {
                return;
            }

            string command = rawCommand.Trim();
            if (command.StartsWith("run ", StringComparison.OrdinalIgnoreCase))
            {
                ExecuteLuaFile(command.Substring(4).Trim());
                return;
            }

            switch (command.ToLowerInvariant())
            {
                case "shutdown":
                    Power.Shutdown();
                    return;
                case "reboot":
                case "restart":
                    Power.Reboot();
                    return;
                case "halt":
                    Power.Halt();
                    return;
                case "panic":
                    PanicHandler.Panic("Intentional panic from Run command");
                    return;
                case "power":
                case "powermanagement":
                    GraphicalApplicationRegistry.Find("Power Management")?.Run();
                    return;
            }

            string appName = command.ToLowerInvariant() switch
            {
                "clock" => "Clock",
                "about" => "About Tinos3",
                "calc" or "calculator" => "Calculator",
                "file explorer" => "File Explorer",
                _ => command
            };

            IApplication? application = GraphicalApplicationRegistry.Find(appName);
            if (application != null)
            {
                application.Run();
            }
            else
            {
                Console.WriteLine($"[Run] Unknown command: {command}");
                Console.WriteLine("[Run] Built-in: clock, about, power, shutdown, reboot, halt, panic, run <path>");
            }
        }

        private void ExecuteLuaFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("[Run] Usage: run <path>");
                return;
            }

            if (!File.Exists(path))
            {
                Console.WriteLine($"[Run] Lua file not found: {path}");
                return;
            }

            try
            {
                var lua = new LuaInterpreter();
                _luaApiRegistrar(lua);
                lua.DoString(File.ReadAllText(path));
            }
            catch (Exception exception)
            {
                Console.WriteLine($"[Run] Failed to execute Lua file '{path}': {exception.Message}");
            }
        }

        private sealed class CachedPanel : Panel
        {
            public CachedPanel(Color color, int x, int y, int width, int height)
                : base(color, x, y, width, height)
            {
            }

            public override void Draw()
            {
                base.Draw();
                SaveCacheBuffer();
            }
        }
    }
}
