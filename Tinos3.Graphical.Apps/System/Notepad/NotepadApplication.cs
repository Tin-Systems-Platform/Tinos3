using System.Drawing;
using System.IO;
using Aura.UI;
using Aura.UI.Components;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Apps.System.Notepad;

public sealed class NotepadApplication : GraphicalApplication
{
    private const string DefaultPath = "/mnt/untitled.txt";
    private TextBox _pathBox = null!;
    private TextBox _editor = null!;
    private Label _status = null!;

    public override string Name => "Notepad";
    public override string Description => "Edit and save text files.";

    protected override ApplicationWindow CreateWindow()
    {
        ApplicationWindow window = CreateCenteredWindow(Name, 720, 560);
        int contentWidth = window.Width - 40;

        _pathBox = new TextBox(20, 32, Math.Max(180, contentWidth - 250), Gui.Font.Height + 12, DefaultPath);
        var newButton = new Button("New", contentWidth - 230, 32, 66, Gui.Font.Height + 12);
        var openButton = new Button("Open", contentWidth - 154, 32, 70, Gui.Font.Height + 12);
        var saveButton = new Button("Save", contentWidth - 74, 32, 74, Gui.Font.Height + 12);

        _editor = new TextBox(20, 88, contentWidth, Math.Max(120, window.Height - 150));
        _editor.Multiline = true;
        _status = new Label("Ready", Color.Black, 20, window.Height - Gui.Font.Height - 22);

        newButton.Click = NewDocument;
        openButton.Click = () => OpenFile(_pathBox.Text.Trim());
        saveButton.Click = SaveFile;

        window.AddChild(_pathBox);
        window.AddChild(newButton);
        window.AddChild(openButton);
        window.AddChild(saveButton);
        window.AddChild(_editor);
        window.AddChild(_status);
        return window;
    }

    public void OpenFile(string path)
    {
        if (!IsInitialized)
        {
            Initialize();
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            _status.Text = "Enter a file path.";
            return;
        }

        try
        {
            _editor.Text = NormalizeNewlines(File.ReadAllText(path));
            _editor.MarkDirty();
            _pathBox.Text = path;
            _pathBox.MarkDirty();
            _status.Text = "Opened " + Path.GetFileName(path);
        }
        catch (Exception exception)
        {
            _status.Text = "Open failed: " + exception.Message;
        }
    }

    private void NewDocument()
    {
        _editor.Text = string.Empty;
        _editor.MarkDirty();
        _pathBox.Text = DefaultPath;
        _pathBox.MarkDirty();
        _status.Text = "New document";
        _editor.Focus();
    }

    private void SaveFile()
    {
        string path = _pathBox.Text.Trim();
        if (path.Length == 0)
        {
            _status.Text = "Enter a file path.";
            return;
        }

        try
        {
            File.WriteAllText(path, _editor.Text);
            _status.Text = "Saved " + Path.GetFileName(path);
        }
        catch (Exception exception)
        {
            _status.Text = "Save failed: " + exception.Message;
        }
    }

    private static string NormalizeNewlines(string text)
    {
        return text.Replace("\r\n", "\n").Replace('\r', '\n');
    }
}
