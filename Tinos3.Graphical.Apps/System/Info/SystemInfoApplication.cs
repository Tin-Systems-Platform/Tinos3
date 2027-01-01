using Aura.UI.Desktop;
using Cosmos.Kernel.System;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Tinos3.Api.Utilities;
using System.Runtime.InteropServices;

namespace Tinos3.Graphical.Apps.System.Info
{
    public class SystemInfoApplication : GraphicalApplication
    {
        public override string Name => "System Info";
        public override string Description => "Show system information.";

        private string MemorySizeToString(long bytes)
        {
            if (bytes < 1024)
            {
                return bytes + " B";
            }
            else if (bytes < 1024 * 1024)
            {
                return (bytes / 1024.0).ToString("F2") + " KB";
            }
            else if (bytes < 1024 * 1024 * 1024)
            {
                return (bytes / (1024.0 * 1024.0)).ToString("F2") + " MB";
            }
            else
            {
                return (bytes / (1024.0 * 1024.0 * 1024.0)).ToString("F2") + " GB";
            }
        }

        protected override ApplicationWindow CreateWindow()
        {
            ApplicationWindow window = CreateCenteredWindow(Name, 600, 400);
            window.AddChild(new Label("System Information:\n\n" +
                "OS Version: " + TVersion.GetTinosVersion() + "\n" +
                "Architecture: " + RuntimeInformation.OSArchitecture + "\n" +
                "CLR Version: " + Environment.Version + "\n" +
                "Cosmos Version: " + Kernel.VersionString + "\n" +
                "Memory: " + MemorySizeToString(GC.GetTotalMemory(false)) + "\n" +
                "Developer: randomusert and contributors", Color.Black, 20, 20));
            return window;
        }

        
    }
    
}
