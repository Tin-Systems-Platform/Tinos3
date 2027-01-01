using System.Collections.Generic;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using System;
using System.Drawing;
using Tinos3.Api.Graphical;
using Tinos.Api.Common.Graphics.Windows;
using Aura.UI;
using Aura.UI.Components;
using AuraWindow = Aura.UI.Desktop.Window;
using Aura.UI.Desktop;
using Aura.UI.Input;

namespace Tinos3.Graphical.Desktop;

public class TWindowManager : Aura.UI.Components.WindowManager
{
    private readonly List<Component> _rootsToUpdate = new();
    private AuraWindow? _movingWindow;
    private Component? _taskbar;
    private Component? _startMenu;
    private int _lastPointerX;
    private int _lastPointerY;

    public void SetDesktopLayers(Component taskbar, Component startMenu)
    {
        _taskbar = taskbar;
        _startMenu = startMenu;
    }

    public void PrioritizeDesktopLayers()
    {
        if (_taskbar == null || _startMenu == null)
        {
            return;
        }

        int desktopZIndex = Math.Max(_taskbar.zIndex, _startMenu.zIndex);
        foreach (Component component in Component.Components)
        {
            if (component.IsRoot
                && component.Visible
                && component != _taskbar
                && component != _startMenu
                && component.zIndex > desktopZIndex)
            {
                BringToFront(_startMenu);
                BringToFront(_taskbar);
                return;
            }
        }
    }

    protected override void DrawHostLayers()
    {
        if (_taskbar?.Visible == true)
        {
            DrawComponent(_taskbar);
        }

        if (_startMenu?.Visible == true)
        {
            DrawComponent(_startMenu);
        }
    }

    public void UpdateComponents()
    {
        UpdateWindowDrag();

        _rootsToUpdate.Clear();
        foreach (Component component in Component.Components)
        {
            if (component.IsRoot && component.Visible)
            {
                _rootsToUpdate.Add(component);
            }
        }

        foreach (Component root in _rootsToUpdate)
        {
            if (root.Visible)
            {
                UpdateTree(root);
            }
        }
    }

    private void UpdateWindowDrag()
    {
        PointerManager pointer = Gui.Pointer;

        if (_movingWindow == null
            && pointer.IsLeftButtonPressed
            && pointer.LeftPressRoot is AuraWindow pressedWindow
            && pressedWindow.Visible
            && pressedWindow.TopBar != null
            && pointer.IsLeftPressOn(pressedWindow.TopBar)
            && !IsWindowButtonAt(pressedWindow, pointer.X, pointer.Y))
        {
            _movingWindow = pressedWindow;
            _lastPointerX = pointer.X;
            _lastPointerY = pointer.Y;
            WindowMoving = true;
            Gui.Windows.BringToFront(pressedWindow);
        }

        if (_movingWindow == null)
        {
            return;
        }

        int deltaX = pointer.X - _lastPointerX;
        int deltaY = pointer.Y - _lastPointerY;
        _lastPointerX = pointer.X;
        _lastPointerY = pointer.Y;

        if (deltaX != 0 || deltaY != 0)
        {
            int maxX = Math.Max(0, Gui.ScreenWidth - _movingWindow.Width);
            int maxY = Math.Max(0, Gui.ScreenHeight - _movingWindow.Height);
            _movingWindow.X = Math.Clamp(_movingWindow.X + deltaX, 0, maxX);
            _movingWindow.Y = Math.Clamp(_movingWindow.Y + deltaY, 0, maxY);
            MarkVisibleComponentsDirty();
        }

        if (pointer.IsLeftButtonReleased || !pointer.IsLeftButtonDown)
        {
            _movingWindow = null;
            WindowMoving = false;
        }
    }

    private static bool IsWindowButtonAt(AuraWindow window, int x, int y)
    {
        return (window.Close != null && window.Close.Visible && window.Close.IsInside(x, y))
            || (window.Minimize != null && window.Minimize.Visible && window.Minimize.IsInside(x, y));
    }

    private static void MarkVisibleComponentsDirty()
    {
        foreach (Component component in Component.Components)
        {
            if (component.Visible)
            {
                component.ForceDirty = true;
            }
        }
    }

    private static void UpdateTree(Component component)
    {
        component.Update();

        foreach (Component child in component.Children)
        {
            if (!child.Visible)
            {
                continue;
            }

            // Window.Update already updates these built-in controls.
            if (component is Aura.UI.Desktop.Window window
                && (child == window.Close || child == window.Minimize))
            {
                continue;
            }

            UpdateTree(child);
        }
    }
}
