using System.Drawing;
using Aura.UI.Components;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Desktop
{
    public sealed class Taskbar : Panel
    {
        public const int TaskbarHeight = 48;

        public Button StartButton { get; }

        public Taskbar(Color color, int x, int y, int width, int height) : base(color, x, y, width, height)
        {
            int buttonHeight = height > 8 ? height - 12 : height;
            StartButton = new Button("Start", 6, (height - buttonHeight) / 2, 84, buttonHeight)
            {
                TextColor = Color.White
            };

            AddChild(StartButton);
        }

        public override void Draw()
        {
            base.Draw();
            SaveCacheBuffer();
        }
    }
}
