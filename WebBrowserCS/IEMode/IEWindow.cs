using mshtml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.ChromiumMode;
using WebBrowserCS.CtrlObj;

namespace WebBrowserCS.IEMode
{
    public partial class IEWindow : Form
    {
        public WebBrowserEx webBrowser1;
        FullScreenForm FullscreenForm;
        private readonly IEExternalScript err;
        private readonly CommonBrowser Common = new CommonBrowser();
        private readonly SCRErrorIE errForm = null;
        private readonly ShortcutHandler shandle;
        string home = Properties.Settings.Default.HomePage;
        bool newtab = true;
        bool useExtJS = true;
        bool isFullscreen = false;
        bool ScriptInjected = false;
        string defaultsearch;
        float IconColwidth;

        public IEWindow(string url = null)
        {
            err = new IEExternalScript();
            errForm = err.createStandaloneElement(this);
            shandle = new ShortcutHandler(this);
            shandle.ShortcutKeyPress += ShortcutKeyPress;
            InitializeComponent();
            InitIEWebview();
            IconColwidth = MainLayoutPanel.ColumnStyles[0].Width;
            Common.FormRequested += () => { return this; };
            string result = Common.IGNet.Check_mode(home, true);
            if (result != "false") home = result;
            webNavigate(home, true);
            webNavigate(url, true);
            MainLayoutPanel.Controls.Add(webBrowser1, 0, 2);
            MainLayoutPanel.SetColumnSpan(webBrowser1, 10);
            Search1.Text = Properties.Settings.Default.Search1;
            Search2.Text = Properties.Settings.Default.Search2;
            Search3.Text = Properties.Settings.Default.Search3;
            Search4.Text = Properties.Settings.Default.Search4;
            Search5.Text = Properties.Settings.Default.Search5;
            defaultsearch = System.Convert.ToString(Properties.Settings.Default.DefaultSearch);
        }

        private void InitIEWebview()
        {
            webBrowser1 = new WebBrowserEx()
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                ObjectForScripting = err
            };
            webBrowser1.ProgressChanged += WebBrowser1_ProgressChanged;
            webBrowser1.Navigated += WebBrowser1_Navigated;
            webBrowser1.Navigating += WebBrowser1_Navigating;
            webBrowser1.DocumentCompleted += WebBrowser1_DocumentCompleted;
            webBrowser1.ScriptError += WebBrowser1_ScriptError;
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
                ShowErrForm();
                return true;
            }
            if (IsShortcut(keyData, Keys.Control, Keys.L))
            {
                GoToUrl.Focus();
                GoToUrl.SelectAll();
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

        private void WebBrowser1_ScriptError(string page, string row, string column, string error, string text)
        {
            err.LogError(this, page, row, column, error, text);
        }

        public void SetCLogState(bool state)
        {
            useExtJS = state;
        }

        public void SetJSErrState(bool state)
        {
            //webBrowser1.ScriptErrorsSuppressed = state;
        }

        public void OpenIE()
        {
            newtab = false;
            string urlHome = home;
            if (Common.IGNet.Check_mode(urlHome) != "false")
                urlHome = Common.IGNet.Check_mode(urlHome);
            webBrowser1.Navigate(urlHome, "_blank");
            newtab = true;
            this.Close();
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
        private void Browser_Load(object sender, EventArgs e)
        {
            switch (defaultsearch)
            {
                case "4": defaultsearch = Properties.Settings.Default.Search1; Search1.Checked = true; break;
                case "3": defaultsearch = Properties.Settings.Default.Search2; Search2.Checked = true; break;
                case "2": defaultsearch = Properties.Settings.Default.Search3; Search3.Checked = true; break;
                case "1": defaultsearch = Properties.Settings.Default.Search4; Search4.Checked = true; break;
                case "0": defaultsearch = Properties.Settings.Default.Search5; Search5.Checked = true; break;
                default: break;
            }
            Setcolor();
            webBrowser1.ObjectForScripting = err;
            if (defaultsearch == "4") defaultsearch = Properties.Settings.Default.Search1;
            else if (defaultsearch == "3") defaultsearch = Properties.Settings.Default.Search2;
            else if (defaultsearch == "2") defaultsearch = Properties.Settings.Default.Search3;
            else if (defaultsearch == "1") defaultsearch = Properties.Settings.Default.Search4;
            else if (defaultsearch == "0") defaultsearch = Properties.Settings.Default.Search5;
            SHDocVw.WebBrowser_V1 axBrowser = (SHDocVw.WebBrowser_V1)webBrowser1.ActiveXInstance;
            axBrowser.NewWindow += AxBrowser_NewWindow;
        }

        void AxBrowser_NewWindow(string URL, int Flags, string TargetFrameName, ref object PostData, string Headers, ref bool Processed)
        {
            if (newtab)
            {
                Processed = true;
                IEWindow browser = new IEWindow();
                browser.Show();
                browser.GoToOuter(URL);
            }
        }

        private void UriChanged(string text = null)
        {
            string url = "New Page";
            string title = url;
            if (webBrowser1.Url != null)
            {
                url = String.Concat(webBrowser1.Url.ToString());
                title = url;
                if (Convert.ToString(webBrowser1.Url).IndexOf("\\") == -1)
                    if (webBrowser1.Document.Title.Length > 0) title = webBrowser1.Document.Title;
            }
            if (text != null) title = text;
            CurrentUrl.Text = url;
            if (!GoToUrl.Focused)
            {
                GoToUrl.Text = url;
            }
            if (isFullscreen && FullscreenForm != null)
            {
                FullscreenForm.ShowFullscreenNavBar(url);
            }
            this.Text = title;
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
                webBrowser1.Navigate(fd.FileName);
            }
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();
        private void CloseToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox aboutBox = new AboutBox();
            aboutBox.ShowDialog();
        }

        private void IEWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IEWindow browser = new IEWindow();
            browser.Show();
        }

        private void ChromiumWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChromeBrowser chrome = new ChromeBrowser();
            chrome.Show();
        }

        private void NewIEInstanceToolStripMenuItem_Click(object sender, EventArgs e) => OpenIE();

        private void TextEditWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileEdit newfile = new FileEdit();
            newfile.Show();
        }

        private void OptionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Options setting = new Options();
            setting.Show();
        }

        private void Back_Click(object sender, EventArgs e) => GoBack();

        private void GoBack()
        {
            if (webBrowser1.CanGoBack) webBrowser1.GoBack();
        }

        private void GoHome_Click(object sender, EventArgs e) => webNavigate(home, true);
        private void Reload_Click(object sender, EventArgs e) => DoReload();

        private void DoReload(bool hard = false)
        {
            if (hard) webBrowser1.Navigate(webBrowser1.Url.ToString());
            else webBrowser1.Refresh();
        }

        private void DoStop()
        {
            webBrowser1.Stop();
            Reload.Image = Properties.Resources.arrow_reload;
            Reload.Click -= Cancel_Click;
            Reload.Click += Reload_Click;
        }

        private void Forward_Click(object sender, EventArgs e) => GoForward();

        private void GoForward()
        {
            if (webBrowser1.CanGoForward) webBrowser1.GoForward();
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

        private void DoFullscreen(bool? fullscreen = null)
        {
            if (fullscreen == null) fullscreen = !isFullscreen;
            if (fullscreen == false)
            {
                if (FullscreenForm != null)
                {
                    FullscreenForm.Close();
                    FullscreenForm = null;
                }
                shandle.SetTarget(this);
                isFullscreen = false;
            }
            else if (!isFullscreen)
            {
                Controls.Remove(webBrowser1);
                FullscreenForm = new FullScreenForm();
                shandle.SetTarget(FullscreenForm);
                isFullscreen = true;
                FullscreenForm.FormClosing += FullScreenForm_FormClosing;
                FullscreenForm.KeyDown += FullScreenForm_KeyDown;
                FullscreenForm.URLChanged += URLChanged;
                FullscreenForm.ReloadFrame += ReloadFrame;
                FullscreenForm.Controls.Add(webBrowser1);
                if (webBrowser1.Url != null) FullscreenForm.ShowFullscreenNavBar(webBrowser1.Url.ToString(), 0);
                FullscreenForm.ShowDialog(FindForm());
            }
        }

        private void ReloadFrame(Control caller) => DoReload();
        private void URLChanged(string url, Control caller) => webNavigate(url);

        private void FullScreenForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            FullscreenForm.Controls.Remove(webBrowser1);
            MainLayoutPanel.Controls.Add(webBrowser1, 0, 2);
            MainLayoutPanel.SetColumnSpan(webBrowser1, 10);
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

        private void WebBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            if (toolStripProgressBar1.Style != ProgressBarStyle.Blocks)
            {
                toolStripProgressBar1.Style = ProgressBarStyle.Blocks;
                toolStripProgressBar1.Value = 100;
            }
            string title = String.Concat(webBrowser1.Url.ToString());
            int oldstep = toolStripProgressBar1.Step;
            int step = oldstep;
            step = toolStripProgressBar1.Maximum - toolStripProgressBar1.Value;
            toolStripProgressBar1.Step = step;
            toolStripProgressBar1.PerformStep();
            toolStripProgressBar1.Step = oldstep;
            status.Text = "Done";
            UriChanged();
            Reload.Image = Properties.Resources.arrow_reload;
            Reload.Click -= Cancel_Click;
            Reload.Click += Reload_Click;
        }

        private void WebBrowser1_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            UriChanged();
            if (!webBrowser1.CanGoBack) { Back.Image = Properties.Resources.arrow_back_disabled; Back.Enabled = false; }
            else { Back.Image = Properties.Resources.arrow_back; Back.Enabled = true; }
            if (!webBrowser1.CanGoForward) { Forward.Image = Properties.Resources.arrow_forward_disabled; Forward.Enabled = false; }
            else { Forward.Image = Properties.Resources.arrow_forward; Forward.Enabled = true; }
            status.Text = "Loading Scripts";
            if (useExtJS)
                try
                {
                    InjectIntoWindowScope();
                    HTMLDocumentEvents2_Event docEvents = (HTMLDocumentEvents2_Event)webBrowser1.Document.DomDocument;
                    docEvents.onreadystatechange += (evt) => InjectIntoWindowScope();
                    HtmlElement head = webBrowser1.Document.GetElementsByTagName("head")[0];
                    HtmlElement scriptEl = webBrowser1.Document.CreateElement("script");
                }
                catch (COMException) { err.error("Cannot debug the page " + CurrentUrl.Text); }
        }

        private void InjectIntoWindowScope()
        {
            if (ScriptInjected || webBrowser1.Document == null) return;

            try
            {
                IHTMLDocument2 doc = (IHTMLDocument2)webBrowser1.Document.DomDocument;
                IHTMLWindow2 win = doc.parentWindow;
                if (win == null) return;

                string jsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "func190520251642343Mon.js");
                string jsCode = File.ReadAllText(jsPath);

                // Execute immediately
                win.execScript(jsCode, "JScript");
                ScriptInjected = true;
            }
            catch (COMException)
            {
                //wait as the document aint ready yet
            }
        }

        public void AddHistory(string url)
        {
            err.LogNaviChange(this, url);
        }

        private void WebBrowser1_Navigating(object sender, WebBrowserNavigatingEventArgs e)
        {
            toolStripProgressBar1.Style = ProgressBarStyle.Marquee;
            toolStripProgressBar1.Value = 50;
            string result = Common.IGNet.Check_mode(e.Url.ToString());
            if (result != "false")
            {
                if (result != e.Url.ToString())
                {
                    e.Cancel = true;
                    webBrowser1.Navigate(result);
                }
            }
            else AddHistory(e.Url.ToString());
            status.Text = "Searching for host...";
            UriChanged();
            Reload.Image = Properties.Resources.cancel;
            Reload.Click -= Reload_Click;
            Reload.Click += Cancel_Click;
            ScriptInjected = false;
        }

        internal void GoToOuter(string url) => webNavigate(url);

        private void WebBrowser1_ProgressChanged(object sender, WebBrowserProgressChangedEventArgs e)
        {
            if (e.CurrentProgress > 0 && e.MaximumProgress > 0 && e.CurrentProgress <= e.MaximumProgress)
            {
                long progress = 100 / (e.MaximumProgress / e.CurrentProgress);
                if (progress >= 1) toolStripProgressBar1.Style = ProgressBarStyle.Blocks;
                toolStripProgressBar1.Value = System.Convert.ToInt32(progress);
                if (status.Text != "Loading Scripts")
                    status.Text = "Downloading...";
                if (isFullscreen && FullscreenForm != null)
                {
                    FullscreenForm.ShowFullscreenProgressBar(Convert.ToInt32(progress));
                }
            }
        }

        private async void CurrentUrl_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(CurrentUrl.Text);
            CurrentUrl.Text = "Copied to clipboard";
            await Task.Delay(500);
            CurrentUrl.Text = System.Convert.ToString(webBrowser1.Url);
        }

        private void TabbedWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BrowserCS tabbed = new BrowserCS();
            tabbed.Show();
        }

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

        private void MdiparentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MDIParent1 mdi = new MDIParent1();
            mdi.Show();
        }

        private void CustomizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Options settings = new Options();
            settings.tabControl1.SelectTab("Customization");
            settings.Show();
        }

        private void GoToUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter)) webBrowser1.Navigate(GoToUrl.Text);
            if (e.KeyData == Keys.X && e.Modifiers == Keys.Control) (sender as TextBox).Cut();
            if (e.KeyData == Keys.C && e.Modifiers == Keys.Control) (sender as TextBox).Copy();
            if (e.KeyData == Keys.V && e.Modifiers == Keys.Control) (sender as TextBox).Paste();
        }

        public void webNavigate(string text, bool RefusePopups = false)
        {
            if (text != null && text.Length > 0)
            {
                string result = Common.IGNet.Check_mode(text, RefusePopups);
                if (result != "false") webBrowser1.Navigate(result);
                webBrowser1.Navigate(text);
            }
        }

        private void ScriptErrorsToolStripMenuItem_Click(object sender, EventArgs e) => ShowErrForm();

        private void ShowErrForm()
        {
            errForm.Show();
            errForm.BringToFront();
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

        private void IEWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.F12) ShowErrForm();
        }

        private void PrintToolStripMenuItem_Click(object sender, EventArgs e) => webBrowser1.ShowPrintDialog();
        private void PrintPreviewToolStripMenuItem_Click(object sender, EventArgs e) => webBrowser1.ShowPrintPreviewDialog();
        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e) => webBrowser1.ShowSaveAsDialog();
        private void SelectAllToolStripMenuItem_Click(object sender, EventArgs e) => webBrowser1.Document.ExecCommand("SelectAll", false, null);
        private void UndoToolStripMenuItem_Click(object sender, EventArgs e) => webBrowser1.Document.ExecCommand("Undo", false, null);
        private void RedoToolStripMenuItem_Click(object sender, EventArgs e) => webBrowser1.Document.ExecCommand("Redo", false, null);
        private void CutToolStripMenuItem_Click(object sender, EventArgs e) => webBrowser1.Document.ExecCommand("Cut", false, null);
        private void CopyToolStripMenuItem_Click(object sender, EventArgs e) => webBrowser1.Document.ExecCommand("Copy", false, null);
        private void PasteToolStripMenuItem_Click(object sender, EventArgs e) => webBrowser1.Document.ExecCommand("Paste", false, null);

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!webBrowser1.Focused)
            {
                bool result = ShortcutKeyPress(keyData);
                if (result == true) return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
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
    }
}
