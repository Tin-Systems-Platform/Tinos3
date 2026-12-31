using Aura.UI.Components;
using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Tinos3.Graphical.Desktop
{
    public class Taskbar : Panel
    {
        public static int TaskbarHeight = 40;

        public Button StartButton;

        public Taskbar(Color color, int x, int y, int width, int height) : base(color, x, y, width, height)
        {
            int startButtonWidth = 70;
            int startButtonHeight = 28;
            int startButtonX = 2;
            int startButtonY = 2;

            StartButton = new Button("Start", startButtonX, startButtonY, startButtonWidth, startButtonHeight);
            StartButton.Click = () =>
            {
                // Handle Start button click event
                Console.WriteLine("Start button clicked!");
            };

            AddChild(StartButton);


        }
    }
}
