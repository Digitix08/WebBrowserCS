using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebBrowserCS.IEMode
{
    public partial class ShortcutHandler : IMessageFilter
    {
        private const int WM_KEYDOWN = 0x0100;
        private Control targetContainer;
        private bool isRegistered;

        [DllImport("user32.dll")]
        private static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        public delegate bool OnShortcutKeyPress(Keys key);
        public event OnShortcutKeyPress ShortcutKeyPress;

        private readonly HashSet<Keys> pressedKeys = new HashSet<Keys>();
        private readonly HashSet<Keys> swallowedKeys = new HashSet<Keys>();

        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_SYSKEYUP = 0x0105;
        private const int WM_SYSCHAR = 0x0106;
        private const int WM_CHAR = 0x0102;
        bool processingShortcut = false;

        public ShortcutHandler(Control targetControl)
        {
            targetContainer = targetControl ?? throw new ArgumentNullException(nameof(targetContainer));

            if (targetContainer.IsHandleCreated)
                Register();

            targetContainer.HandleCreated += OnHandleCreated;
            targetContainer.HandleDestroyed += OnHandleDestroyed;
        }

        private void OnHandleCreated(object sender, EventArgs e) => Register();
        private void OnHandleDestroyed(object sender, EventArgs e) => Unregister();

        private void Register()
        {
            if (!isRegistered)
            {
                Application.AddMessageFilter(this);
                isRegistered = true;
            }
        }

        public void SetTarget(Control target)
        {
            targetContainer = target;
        }

        private void Unregister()
        {
            if (isRegistered)
            {
                Application.RemoveMessageFilter(this);
                isRegistered = false;
            }
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg != WM_KEYDOWN && m.Msg != WM_SYSKEYDOWN)
                return false;

            if (targetContainer == null || !targetContainer.IsHandleCreated)
                return false;

            if (m.HWnd != targetContainer.Handle &&
                !IsChild(targetContainer.Handle, m.HWnd))
                return false;

            Keys key = (Keys)m.WParam.ToInt64() & Keys.KeyCode;
            Keys modifiers = Control.ModifierKeys;
            Keys keyData = key | modifiers;

            return ShortcutKeyPress?.Invoke(keyData) == true;
        }

        public void Dispose()
        {
            targetContainer.HandleCreated -= OnHandleCreated;
            targetContainer.HandleDestroyed -= OnHandleDestroyed;
            Unregister();
        }
    }
}
