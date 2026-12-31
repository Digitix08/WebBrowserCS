using CefSharp;
using CefSharp.Handler;
using CefSharp.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.CtrlObj;
using WebBrowserCS.IEMode;

namespace WebBrowserCS.ChromiumMode
{
    public partial class ChromeBrowser : Form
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
        private bool DevToolsShown = false;
        private float IconColwidth;
        private bool isFullscreen = false;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        FullScreenForm FullscreenForm;
        public ChromeBrowser(string url = null)
        {
            InitializeComponent();
            IconColwidth = MainLayoutPanel.ColumnStyles[0].Width;
            Common.FormRequested += () => { return this; };
            ChromiumWebBrowser1.DisplayHandler = displayer;
            displayer.FullscreenChange += FullscreenChange;
            displayer.ProgressChanged += ChangedProgress;
            ChromiumWebBrowser1.KeyboardHandler = keyhandler;
            keyhandler.KeyPress += Keyhandler_KeyPress;
            string result = Common.IGNet.Check_mode(home, true);
            if (result != "false") home = result;
            webNavigate(home, true);
            webNavigate(url, true);
            Search1.Text = Properties.Settings.Default.Search1;
            Search2.Text = Properties.Settings.Default.Search2;
            Search3.Text = Properties.Settings.Default.Search3;
            Search4.Text = Properties.Settings.Default.Search4;
            Search5.Text = Properties.Settings.Default.Search5;
            defaultsearch = System.Convert.ToString(Properties.Settings.Default.DefaultSearch);
        }

        private void FullscreenChange(bool fullscreen) => DoFullscreen(fullscreen);
        internal void GoToOuter(string url) => webNavigate(url);

        private void ChromeBrowser_Load(object sender, EventArgs e)
        {
            Setcolor();
            switch (defaultsearch)
            {
                case "4": defaultsearch = Properties.Settings.Default.Search1; Search1.Checked = true; break;
                case "3": defaultsearch = Properties.Settings.Default.Search2; Search2.Checked = true; break;
                case "2": defaultsearch = Properties.Settings.Default.Search3; Search3.Checked = true; break;
                case "1": defaultsearch = Properties.Settings.Default.Search4; Search4.Checked = true; break;
                case "0": defaultsearch = Properties.Settings.Default.Search5; Search5.Checked = true; break;
                default: break;
            }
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

        private void Setcolor()
        {
            this.BackColor = Properties.Settings.Default.Windowbgcolor;
            this.ForeColor = Properties.Settings.Default.Textcolor;
            fileToolStripMenuItem.BackColor = Properties.Settings.Default.Elembgcolor;
            ColorSet.SetColorIncludingChildren(this, typeof(Button), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(TextBox), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(StatusStrip), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(MenuStrip), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(ToolStrip), default, default);
        }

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

        private void UriChanged(string text = null)
        {
            string url = "New Page";
            string title = url;
            if (ChromiumWebBrowser1.Address != null)
            {
                url = ChromiumWebBrowser1.Address;
                title = url;
            }
            if (text != null) title = text;
            CurrentUrl.GetCurrentParent().Invoke(new Action(() => CurrentUrl.Text = url));
            bool isFocused = false;
            GoToUrl.Invoke(new Action(() => isFocused = GoToUrl.Focused));
            if (!isFocused)
            {
                GoToUrl.Invoke(new Action(() => GoToUrl.Text = url));
            }
            this.Invoke(new Action(() => this.Text = title));
        }

        private void Back_Click(object sender, EventArgs e) => GoBack();

        private void GoBack()
        {
            if (ChromiumWebBrowser1.CanGoBack) ChromiumWebBrowser1.Back();
        }

        private void Reload_Click(object sender, EventArgs e) => DoReload();
        private void DoReload(bool hard = false) => ChromiumWebBrowser1.Reload(hard);
        private void GoHome_Click(object sender, EventArgs e) => webNavigate(home, true);
        private void Forward_Click(object sender, EventArgs e) => GoForward();

        private void GoForward()
        {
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
            MainLayoutPanel.Controls.Add(ChromiumWebBrowser1, 0, 2);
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

        private void ChromiumWebBrowser1_LoadingStateChanged(object sender, LoadingStateChangedEventArgs e)
        {
            if (e.IsLoading) StartBrowse();
            if (!e.IsLoading) CompleteBrowse();
        }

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
                string result = Common.IGNet.Check_mode(ChromiumWebBrowser1.Address);
                if (result != "false") ChromiumWebBrowser1.Load(result);
                status.Text = "Loading...";
                Reload.Image = Properties.Resources.cancel;
                Reload.Click += Cancel_Click;
            }
        }

        private void ChangedProgress(int value)
        {
            ChromiumWebBrowser1.InvokeOnUiThreadIfRequired(() =>
            {
                long progress = value;
                if (progress >= 1) toolStripProgressBar1.Style = ProgressBarStyle.Blocks;
                toolStripProgressBar1.Value = System.Convert.ToInt32(progress);
                status.Text = "Downloading...";
                if (isFullscreen && FullscreenForm != null)
                {
                    FullscreenForm.ShowFullscreenProgressBar(System.Convert.ToInt32(progress));
                }
            });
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
                int oldstep = toolStripProgressBar1.Step;
                int step = oldstep;
                step = toolStripProgressBar1.Maximum - toolStripProgressBar1.Value;
                toolStripProgressBar1.Step = step;
                toolStripProgressBar1.PerformStep();
                toolStripProgressBar1.Step = oldstep;
                status.Text = "Done";
                Reload.Image = Properties.Resources.arrow_reload;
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

        private void OptionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Options setting = new Options();
            setting.Show();
        }

        private void CustomizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Options settings = new Options();
            settings.tabControl1.SelectTab("Customization");
            settings.Show();
        }

        private void IEWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IEWindow browser = new IEWindow();
            browser.Show();
        }

        private void ChromiumWindowToolStripMenuItem_Click(object sender, EventArgs e) {
            ChromeBrowser chrome = new ChromeBrowser();
            chrome.Show();
        }

        private void TextEditWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileEdit file = new FileEdit();
            file.Show();
        }

        private void TabbedWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BrowserCS TabbedWindow = new BrowserCS();
            TabbedWindow.Show();
        }

        private void WindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChromeBrowser browser = new ChromeBrowser();
            browser.Show();
        }

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox aboutBox = new AboutBox();
            aboutBox.ShowDialog();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();
        private void CloseToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void OpenFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileEdit fileEdit;
            OpenFileDialog fd = new OpenFileDialog
            {
                Title = "Open file...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Text files (*.txt)|*.txt|Html files (*.htm, *.html)|*.htm; *.html",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (fd.ShowDialog() == DialogResult.OK)
            {
                fileEdit = new FileEdit(fd.FileName);
                fileEdit.Show();
            }
        }

        private void PageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog
            {
                Title = "Open file...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Html files (*.htm, *.html)|*.htm; *.html",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (fd.ShowDialog() == DialogResult.OK)
            {
                ChromiumWebBrowser1.Load(fd.FileName);
            }
        }

        private void webNavigate(string text, bool RefusePopups = false)
        {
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

        public void ChangeText(Control place, string text)
        {
            if (this.InvokeRequired)
            {
                Action safeWrite = delegate { ChangeText(place,text); };
                this.Invoke(safeWrite);
            }
            else
            {
                place.Text = text;
            }
        }

        private void ScrDebClose_Click(object sender, EventArgs e)
        {
            split.Panel1.Controls.Remove(ChromiumWebBrowser1);
            MainLayoutPanel.Controls.Remove(split);
            MainLayoutPanel.Controls.Add(ChromiumWebBrowser1, 0, 2);
        }

        private void DevToolsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (ToolStripMenuItem itm in ((ToolStripMenuItem)sender).GetCurrentParent().Items) itm.Checked = false;
            ((ToolStripMenuItem)sender).Checked = true;
        }

        private void DockedToolStripMenuItem_Click(object sender, EventArgs e) => ShowDevToolsDocked();
        private void ShowDevToolsDocked()
        {
            if (!DevToolsShown)
            {
                table.Controls.Add(DebPanel, 0, 1);
                table.SetColumnSpan(DebPanel, 2);
                MainLayoutPanel.Controls.Remove(ChromiumWebBrowser1);
                MainLayoutPanel.Controls.Add(split, 0, 2);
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
                MainLayoutPanel.Controls.Add(ChromiumWebBrowser1, 0, 2);
                standaloneWindowToolStripMenuItem.Enabled = true;
                DevToolsShown = false;
            }
        }

        private void StandaloneWindowToolStripMenuItem_Click(object sender, EventArgs e) => ChromiumWebBrowser1.ShowDevTools();
        private void UndoToolStripMenuItem_Click(object sender, EventArgs e) => ChromiumWebBrowser1.Undo();
        private void RedoToolStripMenuItem_Click(object sender, EventArgs e) => ChromiumWebBrowser1.Redo();
        private void CutToolStripMenuItem_Click(object sender, EventArgs e) => ChromiumWebBrowser1.Cut();
        private void CopyToolStripMenuItem_Click(object sender, EventArgs e) => ChromiumWebBrowser1.Copy();
        private void PasteToolStripMenuItem_Click(object sender, EventArgs e) => ChromiumWebBrowser1.Paste();
        private void SelectAllToolStripMenuItem_Click(object sender, EventArgs e) => ChromiumWebBrowser1.SelectAll();
        private void PrintToolStripMenuItem_Click(object sender, EventArgs e) => ChromiumWebBrowser1.Print();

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
