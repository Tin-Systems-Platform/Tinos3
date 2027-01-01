using System.Drawing;
using Aura.UI;
using Aura.UI.Components;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Apps.System.Terminal;

public sealed class TerminalApplication : GraphicalApplication
{
    private TerminalOutput _output = null!;
    private TextBox _input = null!;

    public Func<string, string>? CommandRunner { get; set; }

    public override string Name => "Terminal";
    public override string Description => "Run LSH commands and Lua code.";

    protected override ApplicationWindow CreateWindow()
    {
        ApplicationWindow window = CreateCenteredWindow(Name, 760, 560);
        int contentWidth = window.Width - 32;
        int outputY = 32;
        int inputY = window.Height - Gui.Font.Height - 44;
        int inputHeight = Gui.Font.Height + 24;

        _output = new TerminalOutput(16, outputY, contentWidth, Math.Max(100, inputY - outputY - 18));
        var inputBackground = new Panel(Color.FromArgb(20, 20, 20), 16, inputY, contentWidth, inputHeight);
        var prompt = new Label("LSH>", Color.LimeGreen, 26, inputY + (inputHeight - Gui.Font.Height) / 2);
        _input = new TextBox(78, inputY + 4, contentWidth - 90, Gui.Font.Height + 12);
        _input.Enter = ExecuteCommand;

        window.AddChild(_output);
        window.AddChild(inputBackground);
        window.AddChild(prompt);
        window.AddChild(_input);
        _input.Focus();
        return window;
    }

    private void ExecuteCommand()
    {
        string command = _input.Text.Trim();
        if (command.Length == 0)
        {
            return;
        }

        _input.Text = string.Empty;
        _input.MarkDirty();

        bool clearScreen = string.Equals(command, "clear", StringComparison.OrdinalIgnoreCase);
        if (clearScreen)
        {
            _output.ClearText();
        }
        else
        {
            _output.Append("LSH> " + command + "\n");
        }

        try
        {
            if (CommandRunner == null)
            {
                throw new InvalidOperationException("The LSH command runner is not available.");
            }

            _output.Append(CommandRunner(command));
        }
        catch (Exception exception)
        {
            _output.Append("Command failed: " + exception.Message + "\n");
        }

        _input.Focus();
    }

    private sealed class TerminalOutput : Component
    {
        private const int MaxHistoryCharacters = 32768;
        private const int HorizontalPadding = 10;
        private const int VerticalPadding = 8;
        private const int LineSpacing = 2;
        private static readonly Color s_background = Color.FromArgb(12, 12, 12);
        private static readonly Color s_border = Color.FromArgb(80, 80, 80);
        private static readonly Color s_text = Color.FromArgb(220, 220, 220);
        private string _text = string.Empty;

        public TerminalOutput(int x, int y, int width, int height)
            : base(x, y, width, height)
        {
        }

        public override void Update()
        {
        }

        public override void Draw()
        {
            Clear(s_background);
            DrawLine(s_border, 0, 0, Width - 1, 0);
            DrawLine(s_border, 0, 0, 0, Height - 1);
            DrawLine(s_border, 0, Height - 1, Width - 1, Height - 1);
            DrawLine(s_border, Width - 1, 0, Width - 1, Height - 1);

            int lineHeight = Gui.Font.Height + LineSpacing;
            int visibleLines = Math.Max(1, (Height - VerticalPadding * 2) / lineHeight);
            int fontWidth = Gui.Font.Width;
            int maxCharacters = Math.Max(1, (Width - HorizontalPadding * 2) / Math.Max(1, fontWidth));
            var lines = new List<string>();
            foreach (string line in _text.Split('\n'))
            {
                if (line.Length == 0)
                {
                    lines.Add(string.Empty);
                    continue;
                }

                for (int position = 0; position < line.Length; position += maxCharacters)
                {
                    lines.Add(line.Substring(position, Math.Min(maxCharacters, line.Length - position)));
                }
            }

            int firstLine = Math.Max(0, lines.Count - visibleLines);
            for (int i = firstLine; i < lines.Count; i++)
            {
                DrawString(lines[i], Gui.Font, s_text, HorizontalPadding,
                    VerticalPadding + (i - firstLine) * lineHeight);
            }
        }

        public void Append(string text)
        {
            if (text.Length == 0)
            {
                return;
            }

            _text += text.Replace("\r\n", "\n").Replace('\r', '\n');
            if (_text.Length > MaxHistoryCharacters)
            {
                int start = _text.IndexOf('\n', _text.Length - MaxHistoryCharacters);
                _text = start >= 0 ? _text[(start + 1)..] : _text[^MaxHistoryCharacters..];
            }

            MarkDirty();
        }

        public void ClearText()
        {
            _text = string.Empty;
            MarkDirty();
        }
    }
}
