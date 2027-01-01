using Aura.UI;
using Aura.UI.Components;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using System;
using System.Collections.Generic;
using System.Text;
using Tinos3.Graphical.Desktop;
using Aura.UI.Drawing;
using Aura.UI.Input;

namespace Tinos3.Graphical
{
    public class GraphicsInitializer
    {
        static Canvas canvas = Canvas.GetFullScreen();
        private static TDesktop? desktop;

        public static void Initialize(Func<string, string> terminalCommandRunner, Action<Cosmos.Executable.Lua.LuaInterpreter> luaApiRegistrar)
        {
            // Cosmos clamps mouse coordinates to its configured screen bounds (1024x768 by default).
            // Keep those bounds in sync with the framebuffer Aura.UI draws onto.
            MouseManager.SetScreenSize(canvas.Width, canvas.Height);

            const int fontSize = 16;
            var bundledFont = new TrueTypeFont(System.IO.File.ReadAllBytes("/cd/font.ttf"), fontSize);
            var guiFont = new OutlineFont(bundledFont, fontSize,
                bundledFont.GetLineHeight(fontSize), bundledFont.GetAscent(fontSize));
            Gui.Initialize(canvas, guiFont, new TWindowManager());
            Gui.BottomInset = Taskbar.TaskbarHeight;
            desktop = new TDesktop(terminalCommandRunner, luaApiRegistrar);
        }

        public static void Draw()
        {
            if (canvas == null)
            {
                throw new InvalidOperationException("GraphicsInitializer not initialized or initializitation failed. Call Initialize() first.");
            }

            if (desktop == null)
            {
                throw new InvalidOperationException("GraphicsInitializer not initialized. Call Initialize() first.");
            }

            // Keep the desktop overlays above application windows before processing pointer input.
            var windowManager = (TWindowManager)Gui.Windows;
            windowManager.PrioritizeDesktopLayers();

            // Read input and update the retained Aura.UI desktop once per frame.
            Gui.Pointer.Update();
            KeyboardInput.Update();
            desktop.Update();
            windowManager.UpdateComponents();
            Gui.Windows.DrawWindows();
            Gui.Pointer.DrawCursor();
            canvas.Display();
        }
    }
}
