using Aura.UI;
using Aura.UI.Components;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using System;
using System.Collections.Generic;
using System.Text;
using Tinos3.Graphical.Desktop;

namespace Tinos3.Graphical
{
    public class GraphicsInitializer
    {
        static Canvas canvas = Canvas.GetFullScreen();

        public static void Initialize()
        {
            Gui.Initialize(canvas, PCScreenFont.DefaultFont);
        }

        public static void Draw()
        {
            if (canvas == null)
            {
                throw new InvalidOperationException("GraphicsInitializer not initialized or initializitation failed. Call Initialize() first.");
            }

            TDesktop desktop = new TDesktop();
            desktop.Draw();

            // Once per frame.
            Gui.Pointer.Update();
            KeyboardInput.Update();                                 // for TextBox and ListBox
            Gui.Windows.DrawWindows();                              // draws what changed, puts the root components on the screen
            Gui.Pointer.DrawCursor();
            canvas.Display();
        }
    }
}
