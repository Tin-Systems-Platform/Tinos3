using System.Drawing;
using System.IO;
using Aura.UI;
using Aura.UI.Components;
using Tinos3.Graphical.Apps.System.Notepad;
using Tinos3.Graphical.Apps.System.Run;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Apps.System.FileExplorer;

public sealed class FileExplorerApplication : GraphicalApplication
{
    private sealed class Entry
    {
        public string FullPath { get; }
        public string DisplayName { get; }
        public bool IsDirectory { get; }

        public Entry(string fullPath, string displayName, bool isDirectory)
        {
            FullPath = fullPath;
            DisplayName = displayName;
            IsDirectory = isDirectory;
        }
    }

    private readonly List<Entry> _entries = new();
    private TextBox _pathBox = null!;
    private ListBox _fileList = null!;
    private Label _status = null!;
    private string _currentPath = "/";

    public override string Name => "File Explorer";
    public override string Description => "Browse directories and open text files.";

    protected override ApplicationWindow CreateWindow()
    {
        ApplicationWindow window = CreateCenteredWindow(Name, 720, 520);
        int contentWidth = window.Width - 40;

        _pathBox = new TextBox(16, 34, contentWidth - 250, Gui.Font.Height + 12, _currentPath);
        _fileList = new ListBox(16, 114, contentWidth, Math.Max(100, window.Height - 178));
        _status = new Label("Ready", Color.Black, 16, window.Height - Gui.Font.Height - 20);

        var goButton = new Button("Go", contentWidth - 228, 34, 54, Gui.Font.Height + 12);
        var upButton = new Button("Up", contentWidth - 166, 34, 54, Gui.Font.Height + 12);
        var refreshButton = new Button("Refresh", contentWidth - 104, 34, 104, Gui.Font.Height + 12);
        var openButton = new Button("Open", 16, 76, 80, 32);

        goButton.Click = NavigateToPath;
        _pathBox.Enter = NavigateToPath;
        upButton.Click = NavigateUp;
        refreshButton.Click = RefreshDirectory;
        openButton.Click = OpenSelectedEntry;
        _fileList.Activated = OpenSelectedEntry;

        window.AddChild(_pathBox);
        window.AddChild(goButton);
        window.AddChild(upButton);
        window.AddChild(refreshButton);
        window.AddChild(openButton);
        window.AddChild(_fileList);
        window.AddChild(_status);

        RefreshDirectory();
        return window;
    }

    private void NavigateToPath()
    {
        _currentPath = _pathBox.Text.Trim();
        RefreshDirectory();
    }

    private void NavigateUp()
    {
        try
        {
            DirectoryInfo? parent = Directory.GetParent(_currentPath);
            if (parent != null)
            {
                _currentPath = parent.FullName;
                RefreshDirectory();
            }
        }
        catch (Exception exception)
        {
            _status.Text = "Cannot move up: " + exception.Message;
        }
    }

    private void RefreshDirectory()
    {
        _entries.Clear();
        _fileList.ClearItems();

        try
        {
            if (!Directory.Exists(_currentPath))
            {
                throw new DirectoryNotFoundException("Directory not found.");
            }

            _pathBox.Text = _currentPath;
            _pathBox.MarkDirty();

            foreach (string directory in Directory.GetDirectories(_currentPath))
            {
                string name = Path.GetFileName(directory);
                _entries.Add(new Entry(directory, name + "/", true));
                _fileList.AddItem(name + "/");
            }

            foreach (string file in Directory.GetFiles(_currentPath))
            {
                string name = Path.GetFileName(file);
                _entries.Add(new Entry(file, name, false));
                _fileList.AddItem(name);
            }

            _status.Text = _entries.Count == 0 ? "This directory is empty" : _entries.Count + " item(s)";
        }
        catch (Exception exception)
        {
            _status.Text = "Cannot open directory: " + exception.Message;
        }
    }

    private void OpenSelectedEntry()
    {
        int selectedIndex = _fileList.SelectedIndex;
        if (selectedIndex < 0 || selectedIndex >= _entries.Count)
        {
            _status.Text = "Select a file or directory to open.";
            return;
        }

        Entry entry = _entries[selectedIndex];
        if (entry.IsDirectory)
        {
            _currentPath = entry.FullPath;
            RefreshDirectory();
            return;
        }

        if (string.Equals(Path.GetExtension(entry.FullPath), ".lua", StringComparison.OrdinalIgnoreCase)
            && GraphicalApplicationRegistry.Find("Run") is RunApplication runApplication)
        {
            runApplication.RunScript(entry.FullPath);
            _status.Text = "Ran " + entry.DisplayName;
            return;
        }

        if (GraphicalApplicationRegistry.Find("Notepad") is NotepadApplication notepad)
        {
            notepad.OpenFile(entry.FullPath);
            notepad.Run();
            _status.Text = "Opened " + entry.DisplayName;
        }
    }
}
