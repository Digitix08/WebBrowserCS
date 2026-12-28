using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Globalization;
using mshtml;
using System.Net;
using WebBrowserCS.CtrlObj;
using System.IO;

namespace WebBrowserCS.IEMode
{
    public partial class IEWebview : UserControl
    {
        WebBrowserEx webBrowser1;
        BrowserCS TabbedWindow;
        FullScreenForm FullscreenForm;
        IEExternalScript err;
        private readonly CommonBrowser Common = new CommonBrowser();
        UserControl errCtrl = null;
        TableLayoutPanel table = new TableLayoutPanel();
        Button ScrErrorClose = new Button {Text = "Close Log", Dock = DockStyle.Fill };
        SplitContainer split = new SplitContainer();
        ShortcutHandler shandle;
        Label lb = new Label {Text = "Log viewer", Dock = DockStyle.Fill, Width = 500 };
        string home = Properties.Settings.Default.HomePage;
        string defaultsearch;
        float IconColwidth;
        bool newtab = true;
        bool useExtJS = true;
        bool ScrErrShown = false;
        bool isFullscreen = false;
        bool ScriptInjected = false;

        public delegate void OnTitleChanged(string value, Control caller);
        public event OnTitleChanged TitleChanged;
        public delegate void OnHistoryAppend(string value, DateTime time, Control caller);
        public event OnHistoryAppend HistoryNewEntry;
        public delegate void OnFaviconChange(string url, Control caller, bool update = false);
        public event OnFaviconChange FaviconChanged;

        public IEWebview(string url, BrowserCS parent)
        {
            TabbedWindow = parent;
            err = new IEExternalScript();
            errCtrl = err.createElement(this, TabbedWindow);
            shandle = new ShortcutHandler(this);
            shandle.ShortcutKeyPress += ShortcutKeyPress;
            InitializeComponent();
            InitIEWebview();
            Search1.Text = Properties.Settings.Default.Search1;
            Search2.Text = Properties.Settings.Default.Search2;
            Search3.Text = Properties.Settings.Default.Search3;
            Search4.Text = Properties.Settings.Default.Search4;
            Search5.Text = Properties.Settings.Default.Search5;
            defaultsearch = Properties.Settings.Default.DefaultSearch.ToString();
            IconColwidth = MainLayoutPanel.ColumnStyles[0].Width;
            Common.FormRequested += () => { return ParentForm; };
            string result = Common.IGNet.Check_mode(home, true);
            if (result != "false") home = result;
            webNavigate(home, true);
            webNavigate(url, true);
            MainLayoutPanel.Controls.Add(webBrowser1, 0, 1);
            MainLayoutPanel.SetColumnSpan(webBrowser1, 10);
            err.SendData(this, webBrowser1.ScriptErrorsSuppressed);
        }
        private void InitIEWebview()
        {
            webBrowser1 = new WebBrowserEx()
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                ObjectForScripting = err,
                WebBrowserShortcutsEnabled = false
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
                ScrErrShowHide();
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
            webBrowser1.ScriptErrorsSuppressed = state;
        }

        private void Setcolor()
        {
            this.BackColor = Properties.Settings.Default.Windowbgcolor;
            this.ForeColor = Properties.Settings.Default.Textcolor;
            ColorSet.SetColorIncludingChildren(this, typeof(Panel), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(StatusStrip), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(TableLayoutPanel), default, default);
        }

        private void IEwebview_Load(object sender, EventArgs e)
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
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            lb.Font = new Font("Arial", 15, FontStyle.Bold, GraphicsUnit.Point);
            table.Controls.Add(ScrErrorClose, 0, 0);
            table.Controls.Add(errCtrl, 0, 1);
            table.Controls.Add(lb, 1, 0);
            table.SetColumnSpan(errCtrl, 2);
            split.Dock = table.Dock = errCtrl.Dock = DockStyle.Fill;
            ScrErrorClose.Click += ScrErrClose_Click;
            split.Panel2.Controls.Add(table);
            Setcolor();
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

        public void ChangeTitle(string text) => TitleChanged?.Invoke(text, this);
        public void ChangeFavicon(string url) => FaviconChanged?.Invoke(url, this, false);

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
            ChangeTitle(title);
            ChangeFavicon("");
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
            MainLayoutPanel.Controls.Add(webBrowser1, 0, 1);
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
            if (toolStripProgressBar1.Style != ProgressBarStyle.Continuous)
            {
                toolStripProgressBar1.Style = ProgressBarStyle.Continuous;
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
            try
            {
                Uri url = webBrowser1.Url;
                string favicon = null;
                if (webBrowser1.Document.DomDocument is mshtml.HTMLDocument document)
                {
                    IHTMLElementCollection linkTags = document.getElementsByTagName("link");
                    foreach (object obj in linkTags)
                    {
                        if (obj is HTMLLinkElement link)
                        {
                            if (!String.IsNullOrEmpty(link.rel) && !String.IsNullOrEmpty(link.href) &&
                                link.rel.Equals("shortcut icon", StringComparison.CurrentCultureIgnoreCase))
                            {
                                favicon = new Uri(url, link.href).AbsoluteUri;
                            }
                        }
                    }
                }
                if (String.IsNullOrEmpty(favicon) && !String.IsNullOrEmpty(url.Host))
                {
                    if (url.IsDefaultPort)
                        favicon = String.Format("{0}://{1}/favicon.ico", url.Scheme, url.Host);
                    else
                        favicon = String.Format("{0}://{1}:{2}/favicon.ico", url.Scheme, url.Host, url.Port);
                }
                if (!String.IsNullOrEmpty(favicon))
                {
                    ChangeFavicon(favicon);
                }
            }
            catch
            {
                ChangeFavicon("");
            }
        }

        private void WebBrowser1_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            UriChanged();
            if (!webBrowser1.CanGoBack) { Back.Image = Properties.Resources.arrow_back_disabled; Back.Enabled = false; }
            else { Back.Image = Properties.Resources.arrow_back; Back.Enabled = true; }
            if (!webBrowser1.CanGoForward) { Forward.Image = Properties.Resources.arrow_forward_disabled; Forward.Enabled = false; }
            else { Forward.Image = Properties.Resources.arrow_forward; Forward.Enabled = true; }
            status.Text = "Loading Scripts";
            if(useExtJS)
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
            HistoryNewEntry?.Invoke(url, DateTime.Now, this);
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

        private void WebBrowser1_ProgressChanged(object sender, WebBrowserProgressChangedEventArgs e)
        {
            if (e.CurrentProgress > 0 && e.MaximumProgress > 0 && e.CurrentProgress <= e.MaximumProgress)
            {
                long progress = 100 / (e.MaximumProgress / e.CurrentProgress);
                if (progress >= 1) toolStripProgressBar1.Style = ProgressBarStyle.Continuous;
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

        private void GoToUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter)) webNavigate(GoToUrl.Text);
        }

        private void webNavigate(string text, bool RefusePopups = false)
        {
            if (text != null && text.Length > 0)
            {
                string result = Common.IGNet.Check_mode(text, RefusePopups);
                if (result != "false") webBrowser1.Navigate(result);
                else webBrowser1.Navigate(text);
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

        private void ScrErr_Click(object sender, EventArgs e) => ScrErrShowHide();
        private void ScrErrClose_Click(object sender, EventArgs e) => ScrErrShowHide();

        private void ScrErrShowHide()
        {
            if(ScrErrShown == false)
            {
                MainLayoutPanel.Controls.Remove(webBrowser1);
                MainLayoutPanel.Controls.Add(split, 0, 1);
                split.Panel1.Controls.Add(webBrowser1);
                MainLayoutPanel.SetColumnSpan(split, 10);
                ScrErrShown = true;
            }
            else
            {
                split.Panel1.Controls.Remove(webBrowser1);
                MainLayoutPanel.Controls.Remove(split);
                MainLayoutPanel.Controls.Add(webBrowser1, 0, 1);
                ScrErrShown = false;
            }
        }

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
