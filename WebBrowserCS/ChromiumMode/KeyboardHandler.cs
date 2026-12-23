using CefSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebBrowserCS.ChromiumMode
{
    class KeyboardHandler : IKeyboardHandler
    {
        public delegate bool OnKeyPress(Keys key, CefEventFlags modifiers, Control caller);
        public event OnKeyPress KeyPress;
        bool isfullscreen = false;
        public bool OnKeyEvent(IWebBrowser chromiumWebBrowser, IBrowser browser, KeyType type, int windowsKeyCode, int nativeKeyCode, CefEventFlags modifiers, bool isSystemKey)
        {
            if (type != KeyType.RawKeyDown)
                return false;
            Keys key = (Keys)windowsKeyCode;
            bool? result = KeyPress?.Invoke(key, modifiers, (Control)chromiumWebBrowser);
            return result == true;
        }

        public bool OnPreKeyEvent(IWebBrowser chromiumWebBrowser, IBrowser browser, KeyType type, int windowsKeyCode, int nativeKeyCode, CefEventFlags modifiers, bool isSystemKey, ref bool isKeyboardShortcut)
        {
            return false;
        }
    }
}
