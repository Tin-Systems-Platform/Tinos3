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

namespace Tinos3.Graphical.Desktop;

public class TWindowManager : Aura.UI.WindowManager
{
    private readonly List<Component> _rootsToUpdate = new();

    public void UpdateComponents()
    {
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
            if (component is Aura.UI.Components.Window window
                && (child == window.Close || child == window.Minimize))
            {
                continue;
            }

            UpdateTree(child);
        }
    }
}
