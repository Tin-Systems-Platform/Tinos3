using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using Aura.UI;
using Aura.UI.Components;
using Aura.UI.Desktop;
using Cosmos.Executable.Lua;
using Tinos3.Graphical.Apps;

namespace Tinos3.Graphical.Lua;

public sealed class GraphicalLuaApi
{
    private sealed class WindowState
    {
        public ApplicationWindow Window { get; }
        public Dictionary<int, TextBox> TextBoxes { get; } = new();
        public int NextTextBoxId { get; set; } = 1;
        public string? CloseCallbackName { get; set; }

        public WindowState(ApplicationWindow window)
        {
            Window = window;
        }
    }

    private sealed class FilePicker
    {
        private readonly GraphicalLuaApi _api;
        private readonly int _windowId;
        private readonly string _callbackName;
        private readonly TextBox _pathBox;
        private readonly ListBox _fileList;
        private readonly Label _status;
        private readonly List<string> _entries = new();
        private readonly List<bool> _directories = new();
        private string _currentPath = "/";

        public FilePicker(GraphicalLuaApi api, int windowId, string callbackName,
            TextBox pathBox, ListBox fileList, Label status)
        {
            _api = api;
            _windowId = windowId;
            _callbackName = callbackName;
            _pathBox = pathBox;
            _fileList = fileList;
            _status = status;
            RefreshDirectory();
        }

        public void NavigateToPath()
        {
            _currentPath = _pathBox.Text.Trim();
            RefreshDirectory();
        }

        public void NavigateUp()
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
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                _status.Text = "Cannot move up: " + exception.Message;
            }
        }

        public void OpenSelectedEntry()
        {
            int selectedIndex = _fileList.SelectedIndex;
            if (selectedIndex < 0 || selectedIndex >= _entries.Count)
            {
                _status.Text = "Select a file or directory.";
                return;
            }

            string path = _entries[selectedIndex];
            if (_directories[selectedIndex])
            {
                _currentPath = path;
                RefreshDirectory();
                return;
            }

            _api.CloseWindow(_windowId);
            _api.InvokeCallback(_callbackName, path);
        }

        private void RefreshDirectory()
        {
            _entries.Clear();
            _directories.Clear();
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
                    _entries.Add(directory);
                    _directories.Add(true);
                    _fileList.AddItem(name + "/");
                }

                foreach (string file in Directory.GetFiles(_currentPath))
                {
                    _entries.Add(file);
                    _directories.Add(false);
                    _fileList.AddItem(Path.GetFileName(file));
                }

                _status.Text = _entries.Count == 0 ? "This directory is empty" : _entries.Count + " item(s)";
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                _status.Text = "Cannot open directory: " + exception.Message;
            }
        }
    }

    private readonly LuaInterpreter _interpreter;
    private readonly Dictionary<int, WindowState> _windows = new();
    private int _nextWindowId = 1;

    private GraphicalLuaApi(LuaInterpreter interpreter)
    {
        _interpreter = interpreter;
    }

    public static void Register(LuaInterpreter interpreter)
    {
        ArgumentNullException.ThrowIfNull(interpreter);
        var api = new GraphicalLuaApi(interpreter);
        RegisterFunction(interpreter.State, api.StartX, "startx");
        RegisterFunction(interpreter.State, api.CreateWindow, "CreateWindow");
        RegisterFunction(interpreter.State, api.AddLabel, "AddLabel");
        RegisterFunction(interpreter.State, api.AddButton, "AddButton");
        RegisterFunction(interpreter.State, api.AddTextBox, "AddTextBox");
        RegisterFunction(interpreter.State, api.GetTextBoxText, "GetTextBoxText");
        RegisterFunction(interpreter.State, api.SetTextBoxText, "SetTextBoxText");
        RegisterFunction(interpreter.State, api.SetWindowTitle, "SetWindowTitle");
        RegisterFunction(interpreter.State, api.SetWindowCloseCallback, "SetWindowCloseCallback");
        RegisterFunction(interpreter.State, api.CloseWindow, "CloseWindow");
        RegisterFunction(interpreter.State, api.MessageBox, "MessageBox");
        RegisterFunction(interpreter.State, api.OpenFileDialog, "OpenFileDialog");

        using Stream frameworkStream = typeof(GraphicalLuaApi).Assembly.GetManifestResourceStream("Tinos3.Graphical.Lua.AppFramework.lua")
            ?? throw new InvalidOperationException("The Lua app framework resource is missing.");
        using var frameworkReader = new StreamReader(frameworkStream);
        interpreter.DoString(frameworkReader.ReadToEnd());
    }

    private static void RegisterFunction(ILuaState lua, CSharpFunctionDelegate function, string name)
    {
        lua.PushCSharpFunction(function);
        lua.SetGlobal(name);
    }

    private int StartX(ILuaState lua)
    {
        string callbackName = ReadString(lua, 1);
        if (!IsValidCallbackName(callbackName))
        {
            return PushError(lua, "startx expects a Lua function name.");
        }

        if (!Gui.IsInitialized)
        {
            return PushError(lua, "The graphical desktop is not initialized.");
        }

        if (!TryInvokeCallback(callbackName, null, out string error))
        {
            return PushError(lua, error);
        }

        lua.PushBoolean(true);
        return 1;
    }

    private int CreateWindow(ILuaState lua)
    {
        string title = ReadString(lua, 1);
        if (!TryReadInteger(lua, 2, out int x)
            || !TryReadInteger(lua, 3, out int y)
            || !TryReadInteger(lua, 4, out int width)
            || !TryReadInteger(lua, 5, out int height))
        {
            return PushError(lua, "CreateWindow expects a title and integer x, y, width, and height values.");
        }

        if (!TryCreateWindow(title, x, y, width, height, out int windowId, out string error))
        {
            return PushError(lua, error);
        }

        lua.PushInteger(windowId);
        return 1;
    }

    private int AddLabel(ILuaState lua)
    {
        if (!TryReadInteger(lua, 1, out int windowId)
            || !TryReadInteger(lua, 2, out int x)
            || !TryReadInteger(lua, 3, out int y))
        {
            return PushError(lua, "AddLabel expects integer window, x, and y values.");
        }

        if (!TryGetWindow(windowId, out WindowState? state))
        {
            return PushError(lua, "Unknown Lua window ID.");
        }

        state.Window.AddChild(new Label(ReadString(lua, 4), Color.Black, x, y));
        lua.PushBoolean(true);
        return 1;
    }

    private int AddButton(ILuaState lua)
    {
        if (!TryReadInteger(lua, 1, out int windowId)
            || !TryReadInteger(lua, 2, out int x)
            || !TryReadInteger(lua, 3, out int y)
            || !TryReadInteger(lua, 4, out int width)
            || !TryReadInteger(lua, 5, out int height))
        {
            return PushError(lua, "AddButton expects integer window, x, y, width, and height values.");
        }

        string callbackName = ReadString(lua, 7);
        if (!IsValidCallbackName(callbackName))
        {
            return PushError(lua, "AddButton expects the name of a Lua callback function.");
        }

        if (!TryGetWindow(windowId, out WindowState? state))
        {
            return PushError(lua, "Unknown Lua window ID.");
        }

        if (width <= 0 || height <= 0 || width > Component.MaxSize || height > Component.MaxSize)
        {
            return PushError(lua, "Button width and height must be between 1 and 999.");
        }

        var button = new Button(ReadString(lua, 6), x, y, width, height);
        button.Click = () => InvokeCallback(callbackName, null);
        state.Window.AddChild(button);
        lua.PushBoolean(true);
        return 1;
    }

    private int AddTextBox(ILuaState lua)
    {
        if (!TryReadInteger(lua, 1, out int windowId)
            || !TryReadInteger(lua, 2, out int x)
            || !TryReadInteger(lua, 3, out int y)
            || !TryReadInteger(lua, 4, out int width)
            || !TryReadInteger(lua, 5, out int height))
        {
            return PushError(lua, "AddTextBox expects integer window, x, y, width, and height values.");
        }

        if (!TryGetWindow(windowId, out WindowState? state))
        {
            return PushError(lua, "Unknown Lua window ID.");
        }

        if (width <= 0 || height <= 0 || width > Component.MaxSize || height > Component.MaxSize)
        {
            return PushError(lua, "Text box width and height must be between 1 and 999.");
        }

        var textBox = new TextBox(x, y, width, height, ReadString(lua, 6));
        int textBoxId = state.NextTextBoxId++;
        state.TextBoxes.Add(textBoxId, textBox);
        state.Window.AddChild(textBox);
        lua.PushInteger(textBoxId);
        return 1;
    }

    private int GetTextBoxText(ILuaState lua)
    {
        if (!TryReadInteger(lua, 1, out int windowId)
            || !TryReadInteger(lua, 2, out int textBoxId))
        {
            return PushError(lua, "GetTextBoxText expects integer window and text box IDs.");
        }

        if (!TryGetWindow(windowId, out WindowState? state)
            || !state.TextBoxes.TryGetValue(textBoxId, out TextBox? textBox))
        {
            return PushError(lua, "Unknown Lua window or text box ID.");
        }

        lua.PushString(textBox.Text);
        return 1;
    }

    private int SetTextBoxText(ILuaState lua)
    {
        if (!TryReadInteger(lua, 1, out int windowId)
            || !TryReadInteger(lua, 2, out int textBoxId))
        {
            return PushError(lua, "SetTextBoxText expects integer window and text box IDs.");
        }

        if (!TryGetWindow(windowId, out WindowState? state)
            || !state.TextBoxes.TryGetValue(textBoxId, out TextBox? textBox))
        {
            return PushError(lua, "Unknown Lua window or text box ID.");
        }

        textBox.Text = ReadString(lua, 3);
        textBox.MarkDirty();
        lua.PushBoolean(true);
        return 1;
    }

    private int SetWindowTitle(ILuaState lua)
    {
        if (!TryReadInteger(lua, 1, out int windowId))
        {
            return PushError(lua, "SetWindowTitle expects an integer window ID.");
        }

        if (!TryGetWindow(windowId, out WindowState? state))
        {
            return PushError(lua, "Unknown Lua window ID.");
        }

        string title = ReadString(lua, 2);
        state.Window.Name = title;
        state.Window.TopBar.Text = title;
        state.Window.TopBar.MarkDirty();
        lua.PushBoolean(true);
        return 1;
    }

    private int SetWindowCloseCallback(ILuaState lua)
    {
        if (!TryReadInteger(lua, 1, out int windowId))
        {
            return PushError(lua, "SetWindowCloseCallback expects an integer window ID.");
        }

        if (!TryGetWindow(windowId, out WindowState? state))
        {
            return PushError(lua, "Unknown Lua window ID.");
        }

        string callbackName = ReadString(lua, 2);
        if (callbackName.Length > 0 && !IsValidCallbackName(callbackName))
        {
            return PushError(lua, "SetWindowCloseCallback expects a Lua callback name or an empty string.");
        }

        state.CloseCallbackName = callbackName.Length == 0 ? null : callbackName;
        lua.PushBoolean(true);
        return 1;
    }

    private int CloseWindow(ILuaState lua)
    {
        if (!TryReadInteger(lua, 1, out int windowId))
        {
            return PushError(lua, "CloseWindow expects an integer window ID.");
        }

        if (!CloseWindow(windowId))
        {
            return PushError(lua, "Unknown Lua window ID.");
        }

        lua.PushBoolean(true);
        return 1;
    }

    private int MessageBox(ILuaState lua)
    {
        string title = ReadString(lua, 1);
        string message = ReadString(lua, 2);
        string type = ReadString(lua, 3);
        Color textColor = type.ToLowerInvariant() switch
        {
            "" or "information" or "info" => Color.Black,
            "warning" => Color.DarkOrange,
            "error" => Color.DarkRed,
            _ => Color.Empty
        };

        if (textColor == Color.Empty)
        {
            return PushError(lua, "MessageBox type must be information, warning, or error.");
        }

        if (!Gui.IsInitialized || Gui.ScreenWidth < 160 || Gui.ScreenHeight < 120)
        {
            return PushError(lua, "The graphical desktop is unavailable or the screen is too small.");
        }

        int width = Math.Min(420, Gui.ScreenWidth);
        int height = Math.Min(200, Gui.ScreenHeight);
        int x = (Gui.ScreenWidth - width) / 2;
        int y = (Gui.ScreenHeight - height) / 2;
        if (!TryCreateWindow(title, x, y, width, height, out int windowId, out string error))
        {
            return PushError(lua, error);
        }

        WindowState state = _windows[windowId];
        state.Window.AddChild(new Label(message, textColor, 20, 42));
        var okButton = new Button("OK", width - 100, height - 48, 80, 30);
        okButton.Click = () => CloseWindow(windowId);
        state.Window.AddChild(okButton);
        lua.PushInteger(windowId);
        return 1;
    }

    private int OpenFileDialog(ILuaState lua)
    {
        string callbackName = ReadString(lua, 1);
        if (!IsValidCallbackName(callbackName))
        {
            return PushError(lua, "OpenFileDialog expects the name of a Lua callback function.");
        }

        if (!Gui.IsInitialized || Gui.ScreenWidth < 240 || Gui.ScreenHeight < 180)
        {
            return PushError(lua, "The graphical desktop is unavailable or the screen is too small.");
        }

        int width = Math.Min(620, Gui.ScreenWidth);
        int height = Math.Min(460, Gui.ScreenHeight);
        int x = (Gui.ScreenWidth - width) / 2;
        int y = (Gui.ScreenHeight - height) / 2;
        if (!TryCreateWindow("Open file", x, y, width, height, out int windowId, out string error))
        {
            return PushError(lua, error);
        }

        var pathBox = new TextBox(16, 34, width - 118, Gui.Font.Height + 12, "/");
        var goButton = new Button("Go", width - 92, 34, 76, Gui.Font.Height + 12);
        var fileList = new ListBox(16, 78, width - 32, height - 160);
        var status = new Label("", Color.Black, 16, height - 66);
        var upButton = new Button("Up", 16, height - 42, 76, 30);
        var openButton = new Button("Open", width - 176, height - 42, 76, 30);
        var cancelButton = new Button("Cancel", width - 92, height - 42, 76, 30);
        WindowState windowState = _windows[windowId];
        windowState.Window.AddChild(pathBox);
        windowState.Window.AddChild(goButton);
        windowState.Window.AddChild(fileList);
        windowState.Window.AddChild(status);
        windowState.Window.AddChild(upButton);
        windowState.Window.AddChild(openButton);
        windowState.Window.AddChild(cancelButton);

        var picker = new FilePicker(this, windowId, callbackName, pathBox, fileList, status);
        pathBox.Enter = picker.NavigateToPath;
        goButton.Click = picker.NavigateToPath;
        upButton.Click = picker.NavigateUp;
        openButton.Click = picker.OpenSelectedEntry;
        fileList.Activated = picker.OpenSelectedEntry;
        cancelButton.Click = () => CloseWindow(windowId);

        lua.PushInteger(windowId);
        return 1;
    }

    private bool TryCreateWindow(string title, int x, int y, int width, int height, out int windowId, out string error)
    {
        windowId = 0;
        if (!Gui.IsInitialized)
        {
            error = "The graphical desktop is not initialized.";
            return false;
        }

        if (width <= 0 || height <= 0 || width > Gui.ScreenWidth || height > Gui.ScreenHeight
            || width > Component.MaxSize || height > Component.MaxSize)
        {
            error = "Window width and height must be positive and fit on the screen.";
            return false;
        }

        x = Math.Clamp(x, 0, Gui.ScreenWidth - width);
        y = Math.Clamp(y, 0, Gui.ScreenHeight - height);
        var window = new ApplicationWindow(title, x, y, width, height);
        window.Visible = true;
        windowId = _nextWindowId++;
        int createdWindowId = windowId;
        WindowState state = new(window);
        _windows.Add(windowId, state);
        if (window.Close != null)
        {
            window.Close.Click = () => CloseWindow(createdWindowId);
        }

        Gui.Windows.BringToFront(window);
        error = string.Empty;
        return true;
    }

    private bool TryGetWindow(int windowId, out WindowState state)
    {
        if (_windows.TryGetValue(windowId, out WindowState? foundState))
        {
            state = foundState;
            return true;
        }

        state = null!;
        return false;
    }

    private bool CloseWindow(int windowId)
    {
        if (!TryGetWindow(windowId, out WindowState state))
        {
            return false;
        }

        _windows.Remove(windowId);
        state.Window.Dispose();
        if (state.CloseCallbackName != null)
        {
            InvokeCallback(state.CloseCallbackName, null);
        }
        return true;
    }

    private void InvokeCallback(string callbackName, string? argument)
    {
        if (!TryInvokeCallback(callbackName, argument, out string error))
        {
            Console.WriteLine("[LUA GUI]: Callback '" + callbackName + "' failed: " + error);
        }
    }

    private bool TryInvokeCallback(string callbackName, string? argument, out string error)
    {
        try
        {
            ILuaState lua = _interpreter.State;
            lua.GetGlobal(callbackName);
            int argumentCount = 0;
            if (argument != null)
            {
                lua.PushString(argument);
                argumentCount = 1;
            }

            lua.Call(argumentCount, 0);
            error = string.Empty;
            return true;
        }
        catch (Exception exception)
        {
            error = exception.Message;
            return false;
        }
    }

    private static bool IsValidCallbackName(string callbackName)
    {
        if (string.IsNullOrEmpty(callbackName)
            || !(callbackName[0] == '_' || IsAsciiLetter(callbackName[0])))
        {
            return false;
        }

        for (int i = 1; i < callbackName.Length; i++)
        {
            char character = callbackName[i];
            if (character != '_' && !IsAsciiLetter(character) && (character < '0' || character > '9'))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsAsciiLetter(char character)
    {
        return (character >= 'A' && character <= 'Z') || (character >= 'a' && character <= 'z');
    }

    private static int PushError(ILuaState lua, string message)
    {
        lua.PushNil();
        lua.PushString(message);
        return 2;
    }

    private static string ReadString(ILuaState lua, int index)
    {
        return lua.ToString(index) ?? string.Empty;
    }

    private static bool TryReadInteger(ILuaState lua, int index, out int value)
    {
        return int.TryParse(ReadString(lua, index), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }

}
