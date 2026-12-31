using CefSharp;
using CefSharp.WinForms;
using CefSharp.WinForms.Handler;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.CtrlObj;

namespace WebBrowserCS.ChromiumMode
{
    public partial class ChromeWebview : UserControl
    {
        private readonly TableLayoutPanel table = new TableLayoutPanel();
        private readonly Button ScrErrorClose = new Button { Text = "Close DevTools" };
        private readonly SplitContainer split = new SplitContainer();
        private readonly Label lb = new Label { Text = "Html dev tools" };
        private readonly Panel DebPanel = new Panel();
        private readonly CommonBrowser Common = new CommonBrowser();
        private readonly DisplayHandler displayer = new DisplayHandler();
        private readonly KeyboardHandler keyhandler = new KeyboardHandler();
        readonly string home = Properties.Settings.Default.HomePage;
        private string defaultsearch;
        private float IconColwidth;
        private bool DevToolsShown = false;
        private bool isFullscreen = false;
        private bool CEFReady = false;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        ChromiumWebBrowser ChromiumWebBrowser1;
        FullScreenForm FullscreenForm;

        public delegate void OnTitleChanged(string value, Control caller);
        public event OnTitleChanged TitleChanged;
        public delegate void OnHistoryAppend(string value, DateTime time, Control caller);
        public event OnHistoryAppend HistoryNewEntry;
        public delegate void OnFaviconChange(string url, Control caller, bool update = false);
        public event OnFaviconChange FaviconChanged;

        public ChromeWebview(string url)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                InitializeComponent();
                IconColwidth = MainLayoutPanel.ColumnStyles[0].Width;
                Common.FormRequested += () => { return ParentForm; };
                string result = Common.IGNet.Check_mode(home, true);
                if (result != "false") home = result;
                status.Text = "Starting up CEF...";
                _ = InitializeCefAsync(home, url);
                Search1.Text = Properties.Settings.Default.Search1;
                Search2.Text = Properties.Settings.Default.Search2;
                Search3.Text = Properties.Settings.Default.Search3;
                Search4.Text = Properties.Settings.Default.Search4;
                Search5.Text = Properties.Settings.Default.Search5;
                defaultsearch = System.Convert.ToString(Properties.Settings.Default.DefaultSearch);
            }
        }

        private async Task InitializeCefAsync(string home, string url = null, bool dontRetry = false)
        {
            bool success = false;
            bool? isInit = false;
            await Task.Run(() => isInit = Cef.IsInitialized);
            if (isInit != true)
            {
                var settings = await Task.Run(() => new CefSettings());
                PleaseWaitLabel.Text += Environment.NewLine + "Loaded settings...";
                try
                {
                    success = await Cef.InitializeAsync(settings);
                }
                catch
                {
                    if (!dontRetry)
                    {
                        _ = InitializeCefAsync(home, url, true);
                        return;
                    }
                    success = false;
                }
            }
            else success = true;

            if (!success)
            {
                MessageBox.Show("CEF initialization failed!");
                return;
            }

            InitializeBrowser(home, url);
        }

        private void InitializeBrowser(string home, string url = null)
        {
            displayer.ProgressChanged += ChangedProgress;
            displayer.FaviconChanged += ChangedFavicon;
            displayer.FullscreenChange += FullscreenChange;
            keyhandler.KeyPress += Keyhandler_KeyPress;
            ChromiumWebBrowser1 = new ChromiumWebBrowser();
            CEFReady = true;
            status.Text = "Ready";
            MainLayoutPanel.Controls.Remove(PleaseWaitLabel);
            MainLayoutPanel.Controls.Add(ChromiumWebBrowser1, 0, 1);
            MainLayoutPanel.SetColumnSpan(ChromiumWebBrowser1, 10);
            ChromiumWebBrowser1.DisplayHandler = displayer;
            ChromiumWebBrowser1.KeyboardHandler = keyhandler;
            ChromiumWebBrowser1.Dock = DockStyle.Fill;
            ChromiumWebBrowser1.Margin = Padding.Empty;
            ChromiumWebBrowser1.TitleChanged += ChromiumWebBrowser1_TitleChanged;
            ChromiumWebBrowser1.AddressChanged += ChromiumWebBrowser1_AddressChanged;
            ChromiumWebBrowser1.LoadingStateChanged += ChromiumWebBrowser1_LoadingStateChanged;
            webNavigate(home, true);
            webNavigate(url, true);
        }

        private void FullscreenChange(bool fullscreen) => DoFullscreen(fullscreen);

        private bool Keyhandler_KeyPress(Keys keyData, CefEventFlags modifiers, Control caller)
        {
            int msgType = WM_KEYDOWN;
            bool ctrl = (modifiers & CefEventFlags.ControlDown) != 0;
            bool shift = (modifiers & CefEventFlags.ShiftDown) != 0;
            bool alt = (modifiers & CefEventFlags.AltDown) != 0;
            if (ctrl) keyData = keyData | Keys.Control;
            if (shift) keyData = keyData | Keys.Shift;
            if (alt) { keyData = keyData | Keys.Menu; msgType = WM_SYSKEYDOWN; }

            Message msg = Message.Create(
                caller.Handle,
                msgType,
                (IntPtr)(keyData & Keys.KeyCode),
                IntPtr.Zero
            );

            return ProcessCmdKey(ref msg, keyData);
        }

        private bool ShortcutKeyPress(Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                if (isFullscreen) DoFullscreen(false);
                else DoStop();
                return true;
            }
            if (keyData == Keys.F11)
            {
                DoFullscreen();
                return true;
            }
            if (keyData == Keys.F12)
            {
                ChromiumWebBrowser1.InvokeOnUiThreadIfRequired(() => ShowDevToolsDocked());
                return true;
            }
            if (IsShortcut(keyData, Keys.Control, Keys.L))
            {
                ChromiumWebBrowser1.InvokeOnUiThreadIfRequired(() =>
                {
                    GoToUrl.Focus();
                    GoToUrl.SelectAll();
                });
            }
            if (IsShortcut(keyData, Keys.Control, Keys.R))
            {
                DoReload();
            }
            if (IsShortcut(keyData, Keys.Control | Keys.Shift, Keys.R))
            {
                DoReload(true);
            }
            if (IsShortcut(keyData, Keys.Alt, Keys.Left))
            {
                GoBack();
                return true;
            }
            if (IsShortcut(keyData, Keys.Alt, Keys.Right))
            {
                GoForward();
                return true;
            }
            return false;
        }

        private bool IsShortcut(Keys keyData, Keys modifier, Keys key)
        {
            return (keyData & Keys.Modifiers) == modifier &&
                   (keyData & Keys.KeyCode) == key;
        }

        private void Setcolor()
        {
            this.BackColor = Properties.Settings.Default.Windowbgcolor;
            this.ForeColor = Properties.Settings.Default.Textcolor;
            ColorSet.SetColorIncludingChildren(this, typeof(Panel), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(StatusStrip), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(TableLayoutPanel), default, default);
        }

        private void Chromewebview_Load(object sender, EventArgs e)
        {
            Setcolor();
            if (defaultsearch == "4") defaultsearch = Properties.Settings.Default.Search1;
            else if (defaultsearch == "3") defaultsearch = Properties.Settings.Default.Search2;
            else if (defaultsearch == "2") defaultsearch = Properties.Settings.Default.Search3;
            else if (defaultsearch == "1") defaultsearch = Properties.Settings.Default.Search4;
            else if (defaultsearch == "0") defaultsearch = Properties.Settings.Default.Search5;
            split.Dock = DockStyle.Fill;
            table.Dock = DockStyle.Fill;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            lb.Font = new Font("Arial", 15, FontStyle.Bold, GraphicsUnit.Point);
            lb.Width = 500;
            table.Controls.Add(ScrErrorClose, 0, 0);
            table.Controls.Add(lb, 1, 0);
            table.SetColumnSpan(DebPanel, 2);
            ScrErrorClose.Click += ScrDebClose_Click;
            split.Panel2.Controls.Add(table);
            Setcolor();
        }

        private void UriChanged(string text = null)
        {
            ChromiumWebBrowser1.InvokeOnUiThreadIfRequired(() =>
            {
                string url = "New Page";
                string title = url;
                if (ChromiumWebBrowser1.Address != null)
                {
                    url = ChromiumWebBrowser1.Address;
                    title = url;
                }
                if (text != null) title = text;
                CurrentUrl.Text = url;
                bool isFocused = GoToUrl.Focused;
                if (!isFocused)
                {
                    GoToUrl.Text = url;
                }
                ChangeTitle(title);
                if (isFullscreen && FullscreenForm != null)
                {
                    FullscreenForm.ShowFullscreenNavBar(url);
                }
                FaviconChanged?.Invoke("", this, true);
            });
        }

        private void Back_Click(object sender, EventArgs e) => GoBack();

        private void GoBack()
        {
            if (!CEFReady) return;
            if (ChromiumWebBrowser1.CanGoBack) ChromiumWebBrowser1.Back();
        }

        private void Reload_Click(object sender, EventArgs e) => DoReload();

        private void DoReload(bool hard = false)
        {
            if (!CEFReady) return;
            ChromiumWebBrowser1.Reload(hard);
        }

        private void GoHome_Click(object sender, EventArgs e) => webNavigate(home, true);
        private void Forward_Click(object sender, EventArgs e) => GoForward();

        private void GoForward()
        {
            if (!CEFReady) return;
            if (ChromiumWebBrowser1.CanGoForward) ChromiumWebBrowser1.Forward();
        }

        private void GoTo_Click(object sender, EventArgs e) => webNavigate(GoToUrl.Text);
        private void Search_Click(object sender, EventArgs e) => webNavigate(defaultsearch + GoToUrl.Text);
        private void DoSearch_Click(object sender, EventArgs e) => webNavigate(((ToolStripItem)sender).Text + GoToUrl.Text);
        private void Cancel_Click(object sender, EventArgs e)
        {
            DoStop();
            Bitmap pic = new Bitmap(((PictureBox)sender).Image);
            for (int y = 0; (y <= (pic.Height - 1)); y++)
            {
                for (int x = 0; (x <= (pic.Width - 1)); x++)
                {
                    Color inv = pic.GetPixel(x, y);
                    inv = Color.FromArgb(inv.A, (255 - inv.R), (255 - inv.G), (255 - inv.B));
                    pic.SetPixel(x, y, inv);
                }
            }
            ((PictureBox)sender).Image = pic;
        }

        private void DoStop()
        {
            if (!CEFReady) return;
            ChromiumWebBrowser1.Stop();
            Reload.Image = Properties.Resources.arrow_reload;
            Reload.Click -= Cancel_Click;
            Reload.Click += Reload_Click;
        }

        private void DoFullscreen(bool? fullscreen = null)
        {
            if (fullscreen == null) fullscreen = !isFullscreen;
            ChromiumWebBrowser1.InvokeOnUiThreadIfRequired(() =>
            {
                if (fullscreen == false)
                {
                    ChromiumWebBrowser1.ExecuteScriptAsync("document.exitFullscreen();");
                    if (FullscreenForm != null)
                    {
                        FullscreenForm.Close();
                        FullscreenForm = null;
                    }
                    isFullscreen = false;
                }
                else if (!isFullscreen)
                {
                    Controls.Remove(ChromiumWebBrowser1);
                    FullscreenForm = new FullScreenForm();
                    isFullscreen = true;
                    FullscreenForm.FormClosing += FullScreenForm_FormClosing;
                    FullscreenForm.KeyDown += FullScreenForm_KeyDown;
                    FullscreenForm.URLChanged += URLChanged;
                    FullscreenForm.ReloadFrame += ReloadFrame;
                    FullscreenForm.Controls.Add(ChromiumWebBrowser1);
                    FullscreenForm.ShowFullscreenNavBar(ChromiumWebBrowser1.Address, 0);
                    FullscreenForm.ShowDialog(FindForm());
                }
            });
        }

        private void ReloadFrame(Control caller) => DoReload();
        private void URLChanged(string url, Control caller) => webNavigate(url);

        private void FullScreenForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            FullscreenForm.Controls.Remove(ChromiumWebBrowser1);
            MainLayoutPanel.Controls.Add(ChromiumWebBrowser1, 0, 1);
            MainLayoutPanel.SetColumnSpan(ChromiumWebBrowser1, 10);
            FullscreenForm = null;
            isFullscreen = false;
        }

        private void FullScreenForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.F11)
            {
                DoFullscreen(false);
                e.Handled = true;
            }
        }

        private async void CurrentUrl_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(status.Text);
            status.Text = "Copied to clipboard";
            await Task.Delay(500);
            status.Text = System.Convert.ToString(ChromiumWebBrowser1.Address);
        }

        private void ChromiumWebBrowser1_AddressChanged(object sender, AddressChangedEventArgs e)
        {
            UriChanged();
        }

        private void ChromiumWebBrowser1_TitleChanged(object sender, TitleChangedEventArgs e)
        {
            UriChanged(e.Title);
        }

        public void ChangeTitle(string text) => TitleChanged?.Invoke(text, this);

        private void ChromiumWebBrowser1_LoadingStateChanged(object sender, LoadingStateChangedEventArgs e)
        {
            if (e.IsLoading) StartBrowse();
            if (!e.IsLoading) CompleteBrowse();
        }

        public void AddHistory(string url) => HistoryNewEntry?.Invoke(url, DateTime.Now, this);

        private void StartBrowse()
        {
            if (this.InvokeRequired)
            {
                Action safeWrite = delegate { StartBrowse(); };
                this.Invoke(safeWrite);
            }
            else
            {
                toolStripProgressBar1.Style = ProgressBarStyle.Marquee;
                toolStripProgressBar1.Value = 50;
                if (Common.IGNet.Check_mode(ChromiumWebBrowser1.Address) != "false")
                    ChromiumWebBrowser1.Load(Common.IGNet.Check_mode(ChromiumWebBrowser1.Address));
                else AddHistory(ChromiumWebBrowser1.Address);
                status.Text = "Loading...";
                Reload.Image = Properties.Resources.cancel;
                Reload.Click -= Reload_Click;
                Reload.Click += Cancel_Click;
            }
        }

        private void ChangedProgress(int value)
        {
            if (this.InvokeRequired)
            {
                Action safeWrite = delegate { ChangedProgress(value); };
                this.Invoke(safeWrite);
            }
            else
            {
                long progress = value;
                if (progress >= 1) toolStripProgressBar1.Style = ProgressBarStyle.Blocks;
                toolStripProgressBar1.Value = System.Convert.ToInt32(progress);
                status.Text = "Downloading...";
                if (isFullscreen && FullscreenForm != null)
                {
                    FullscreenForm.ShowFullscreenProgressBar(System.Convert.ToInt32(progress));
                }
            }
        }

        private void ChangedFavicon(string uri)
        {
            FaviconChanged?.Invoke(uri, this, false);
        }

        private void CompleteBrowse()
        {
            if (this.InvokeRequired)
            {
                Action safeWrite = delegate { CompleteBrowse(); };
                this.Invoke(safeWrite);
            }
            else
            {
                if (toolStripProgressBar1.Style != ProgressBarStyle.Blocks)
                {
                    toolStripProgressBar1.Style = ProgressBarStyle.Blocks;
                    toolStripProgressBar1.Value = 100;
                }
                string title = ChromiumWebBrowser1.Address;
                status.Text = "Done";
                Reload.Image = Properties.Resources.arrow_reload;
                Reload.Click -= Cancel_Click;
                Reload.Click += Reload_Click;
                if (!ChromiumWebBrowser1.CanGoBack) Change(Back, false, Properties.Resources.arrow_back_disabled);
                else Change(Back, true, Properties.Resources.arrow_back);
                if (!ChromiumWebBrowser1.CanGoForward) Change(Forward, false, Properties.Resources.arrow_forward_disabled);
                else Change(Forward, true, Properties.Resources.arrow_forward);
            }
        }

        public void Change(Control place, bool ToChange, Bitmap image)
        {
            if (this.InvokeRequired)
            {
                Action safeWrite = delegate { Change(place, ToChange, image); };
                this.Invoke(safeWrite);
            }
            else
            {
                place.Enabled = ToChange;
                ((PictureBox)place).Image = image;
            }
        }

        private void GoToUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter)) webNavigate(GoToUrl.Text);
        }

        private void webNavigate(string text, bool RefusePopups = false)
        {
            if (!CEFReady) return;
            if (text != null && text.Length > 0)
            {
                string result = Common.IGNet.Check_mode(text, RefusePopups);
                if (result != "false") ChromiumWebBrowser1.Load(result);
                ChromiumWebBrowser1.Load(text);
            }
        }

        private void Picture_invert(object sender, MouseEventArgs e)
        {
            Bitmap pic = new Bitmap(((PictureBox)sender).Image);
            for (int y = 0; (y <= (pic.Height - 1)); y++)
            {
                for (int x = 0; (x <= (pic.Width - 1)); x++)
                {
                    Color inv = pic.GetPixel(x, y);
                    inv = Color.FromArgb(inv.A, (255 - inv.R), (255 - inv.G), (255 - inv.B));
                    pic.SetPixel(x, y, inv);
                }
            }
            ((PictureBox)sender).Image = pic;
        }

        private void DebMode_Click(object sender, EventArgs e)
        {
            foreach (ToolStripMenuItem itm in DebMode.DropDownItems)
            {
                if (itm.Checked)
                {
                    if (itm.Text == "Docked")
                    {
                        //MessageBox.Show(DebPanel.Width.ToString() + " " + table.Width.ToString() + " " + table.GetColumnSpan(DebPanel).ToString());
                        ShowDevToolsDocked();
                    }
                    else ShowDevTools();
                }
            }
        }

        private void ShowDevTools() => ChromiumWebBrowser1.ShowDevTools();
        private void ShowDevToolsDocked()
        {
            if (!DevToolsShown)
            {
                table.Controls.Add(DebPanel, 0, 1);
                table.SetColumnSpan(DebPanel, 2);
                MainLayoutPanel.Controls.Remove(ChromiumWebBrowser1);
                MainLayoutPanel.Controls.Add(split, 0, 1);
                MainLayoutPanel.SetColumnSpan(split, 10);
                DebPanel.Dock = DockStyle.Fill;
                if (ChromiumWebBrowser1.ShowDevToolsDocked(DebPanel, "DevTools") == null)
                    MessageBox.Show("Please reopen the tab", "Error opening DevTools");
                ChromiumWebBrowser1.ShowDevToolsDocked(DebPanel, "DevTools");
                split.Panel1.Controls.Add(ChromiumWebBrowser1);
                standaloneWindowToolStripMenuItem.Enabled = false;
                DevToolsShown = true;
            }
            else
            {
                split.Panel1.Controls.Remove(ChromiumWebBrowser1);
                MainLayoutPanel.Controls.Remove(split);
                MainLayoutPanel.Controls.Add(ChromiumWebBrowser1, 0, 1);
                standaloneWindowToolStripMenuItem.Enabled = true;
                DevToolsShown = false;
            }
        }

        private void ScrDebClose_Click(object sender, EventArgs e)
        {
            ShowDevToolsDocked();
        }

        private void DevToolsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (ToolStripMenuItem itm in ((ToolStripMenuItem)sender).GetCurrentParent().Items) itm.Checked = false;
            ((ToolStripMenuItem)sender).Checked = true;
        }

        private void MainLayoutPanel_Resize(object sender, EventArgs e)
        {
            if (MainLayoutPanel.Width < 300)
            {
                MainLayoutPanel.ColumnStyles[1].Width = 0;
                MainLayoutPanel.ColumnStyles[2].Width = 0;
            }
            else
            {
                MainLayoutPanel.ColumnStyles[1].Width = IconColwidth;
                MainLayoutPanel.ColumnStyles[2].Width = IconColwidth;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (ShortcutKeyPress(keyData))
                return true;

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
