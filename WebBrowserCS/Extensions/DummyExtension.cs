using IGExtensionCS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebBrowserCS.Extensions
{
    public class DummyTab : IExtension, ITab
    {
        public string Id { get; set; } = "00000000-0000-0000-0000-000000000000";
        public string Name { get; set; } = "Dummy Tab";
        public string Version => "0.0.0.0";
        public string Author => "undefined";
        public string Description => "This extension does not use ExtensionV2 features";
        public string MinVersion => "0.0.0.0";
        public string Icon => "";
        public string DllName { get; set; }
        public string ClassName { get; set; }
        public bool SupportsResize => true;
        public bool SupportsFullScreen => false;
        public string Title { get; set; } = "Extension";
        public string Favicon => "";
        public UserControl Control { get; set; } = null;

        public event Action<string> TitleChanged;
        public event Action<string> FaviconChanged;

        public void Initialize(IHostContext context) { }
        public void OnLoaded() { }
        public void OnMinimize() { }
        public void OnResize(int width, int height) { }
        public void OnRestore() { }
        public void OnTabClosing() { }
        public void OnTabLoaded() { }
        public void OnTabOpened() { }
        public void OnTabUnloaded() { }
        public void OnUnloaded() { }
    }

    public class DummyWindow : IExtension, IWindow
    {
        public string Id { get; set; } = "00000000-0000-0000-0000-000000000000";
        public string Name { get; set; } = "Dummy Window";
        public string Version => "0.0.0.0";
        public string Author => "undefined";
        public string Description => "This extension does not use ExtensionV2 features";
        public string MinVersion => "0.0.0.0";
        public string Icon => "";
        public string DllName { get; set; }
        public string ClassName { get; set; }
        public bool SupportsResize => true;
        public bool SupportsFullScreen => false;
        public string Title { get; set; } = "Extension";
        public string Favicon => "";

        public event Action<string> TitleChanged;
        public event Action<string> FaviconChanged;
        public event Action<int, int> Resize;
        public event Action<bool> Maximize;
        public event Action<bool> Minimize;
        public event Action<int, int> Restore;
        public event Action<bool> Closing;

        public void Initialize(IHostContext context) { }
        public void OnLoaded() { }
        public void OnWindowOpened() { }
        public void OnWindowClosing() { }
        public void OnUnloaded() { }
    }
}
