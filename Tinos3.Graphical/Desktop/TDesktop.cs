using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Tinos3.Graphical.Desktop
{
    public class TDesktop
    {
        public Taskbar Taskbar;

        private Canvas canvas = Canvas.GetFullScreen();

        public TDesktop()
        {
            Taskbar = new Taskbar(Color.Gray, canvas.Width - Taskbar.TaskbarHeight, canvas.Height - Taskbar.TaskbarHeight, canvas.Width, Taskbar.TaskbarHeight);
        }

        public void Draw()
        {
            Taskbar.Draw();
        }
    }
}
