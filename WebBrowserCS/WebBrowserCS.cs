using IGExtensionCS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.ChromiumMode;
using WebBrowserCS.CtrlObj;
using WebBrowserCS.Extensions;
using WebBrowserCS.IEMode;

namespace WebBrowserCS
{
    public partial class BrowserCS : Form
    {
        [DllImport("user32.dll")]
        public static extern int SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        [DllImport("user32.dll")]
        public static extern IntPtr GetParent(IntPtr hWnd);


        string home = Properties.Settings.Default.HomePage;
        string defaultsearch;
        string[] SupportedHTMLTypes = { ".htm", ".html", ".xhtm", ".xhtml", ".mhtm", ".mhtml" };
        int OpenTabs = 0, pos = 0, SelectedTab = 0, SelTabOld = -1;
        int tabOffset = 3;
        bool NoExtensions = false;
        bool LoadedExtV1 = false;
        bool LoadedExtV2 = false;
        public CommonBrowser Common;
        
        public ExtensionManager ExtMng;
        public List<string[]> AvailTabs = new List<string[]>();
        List<TabContent> Tabs = new List<TabContent>();
        List<ExtensionTab> ExtensionTabs = new List<ExtensionTab>();
        List<ToolStripItem> ExtV1Ctrl = new List<ToolStripItem>();
        List<ToolStripItem> ExtV2Ctrl = new List<ToolStripItem>();
        public BrowserCS()
        {
            pos += tabOffset;
            InitializeComponent();
            Search1.Text = Properties.Settings.Default.Search1;
            Search2.Text = Properties.Settings.Default.Search2;
            Search3.Text = Properties.Settings.Default.Search3;
            Search4.Text = Properties.Settings.Default.Search4;
            Search5.Text = Properties.Settings.Default.Search5;
            defaultsearch = System.Convert.ToString(Properties.Settings.Default.DefaultSearch);
            Common = new CommonBrowser();
            Common.FormRequested += () => { return this; };
            Common.NavigateNewTo += (url) => NewTab(url);
            ExtMng = Common.ExtMng;
            ExtMng.TabV1Launched += LoadTabOld;
            ExtMng.TabV2Launched += LoadTab;
            ExtMng.ExtV1Ready += ExtV1Ready;
            ExtMng.ExtV2Ready += ExtV2Ready;
            AddTab(Tab0, tabSelect0);
            tabSelect0.setData("Start page");
            tabSelect0.SelectTab(); ;
        }

        private void Setcolor()
        {
            if (Properties.Settings.Default.Textcolor == Properties.Settings.Default.Elembgcolor)
            {
                Color inv = Properties.Settings.Default.Textcolor;
                inv = Color.FromArgb(inv.A, (255 - inv.R), (255 - inv.G), (255 - inv.B));
                MessageBox.Show("The Text color is the same as the background color (" + Properties.Settings.Default.Elembgcolor.ToString() + ")." + Environment.NewLine + "To make sure you can use the app, we will change it to the opposite color (" + inv.ToString() + ")");
                Properties.Settings.Default.Textcolor = inv;
                Properties.Settings.Default.Save();
            }
            
            this.BackColor = Properties.Settings.Default.Windowbgcolor;
            this.ForeColor = Properties.Settings.Default.Textcolor;
            ColorSet.SetColorIncludingChildren(this, typeof(Button), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(TextBox), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(Panel), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(MenuStrip), default, default);
            ColorSet.SetColorIncludingChildren(this, typeof(ToolStrip), default, default);
            TabSelectPanel.BackColor = Properties.Settings.Default.Windowbgcolor;
        }

        private void WebBrowserCS_Load(object sender, EventArgs e)
        {
            //BrowserCS.BrowserCS_show();
            if (Program.StartArgs.Length != 0)
            {
                if (Program.StartArgs[0] == "/help" || Program.StartArgs[0] == "/h") Console.WriteLine("please use command line to only specify filepaths");
                else StartArgsHandler(Program.StartArgs[0]);
            }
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

            AvailTabs.Add(new string[] { newTabToolStripMenuItem.DropDownItems[0].Text, "NewIETab" });
            AvailTabs.Add(new string[] { newTabToolStripMenuItem.DropDownItems[1].Text, "NewChromiumTab" });
            Common.IGNet.OlStateChanged += state => { OLCheck(); };
            OLCheck();
            if (!NoExtensions)
            {
                string extensions = Properties.Settings.Default.EnabledExt;
                string[] exts = extensions.Split(',');
                if (exts.Contains("ExtV2")) ExtMng.LoadExtV2();
                if (exts.Contains("ExtV1")) ExtMng.LoadExtV1();
            }
            SelectTab(Tabs.Count - 1);
        }

        private void OLCheck()
        {
            string result = Common.IGNet.Check_mode(Properties.Settings.Default.HomePage, true);
            if (result != "false")
                home = result;
        }

        private void StartArgsHandler(string Args)
        {
            if (Args.StartsWith("/"))
            {
                if (Args.ToLower().Contains("startie")) { NoExtensions = true; IERedirect(); }
                if (Args.ToLower().Contains("noext")) NoExtensions = true;
                if (Args.ToLower().Contains("help") || Args.ToLower().Contains("h"))
                {
                    string text = "it is recommended to use command line to specify filepaths" + Environment.NewLine
                      + "Commands:" + Environment.NewLine
                      + "/h or /help: Show this screen" + Environment.NewLine
                      + "/startie: Starts a standalone iexplore.exe window" + Environment.NewLine
                      + "/noext: Disables extensions";
                    MessageBox.Show(text, "WebBrowserCS CMD Help");
                }
            }
            else if ((Args.IndexOf("\\") != -1 && Path.GetExtension(Args) != null) || Args.Contains("http"))
            {
                string path = Path.GetExtension(Args);
                if (SupportedHTMLTypes.Contains(path) || Args.Contains("http"))
                {
                    NewTab(Args);
                }
                else if (path == ".xml") NewTab(Args);
                else if (path == ".txt") NewTab(Args, "FileTab");
            }
        }

        public void IERedirect()
        {
            IEWindow NewIE = new IEWindow();
            NewIE.OpenIE();
            Application.Exit();
        }

        //tab thingies
        private void AddTab(Panel pnl, Tab btn)
        {
            Tabs.Add(new TabContent() { Tab = btn, Panel = pnl }) ;
            pnl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Remove(tableLayoutPanel1.GetControlFromPosition(0, 3));
            tableLayoutPanel1.Controls.Add(pnl, 0, 3);
            TabSelectPanel.Controls.Add(btn);
            btn.Location = new Point(pos, 0);
            pos += btn.Width + 5;
            NewTabBtn.Location = new Point(pos, 0);
            SelectedTab = Tabs.Count - 1;
            SelectTab(SelectedTab);
        }

        private void TabSelector(Control Caller)
        {
            if(Caller is Tab CallerTab)
            {
                SelectTab(Tabs.FindIndex(x => x.Tab == CallerTab));
            }
        }

        private void SelectTab(int tabIndex)
        {
            SelectedTab = tabIndex;
            if (SelTabOld >= Tabs.Count || SelTabOld < 0) SelTabOld = Tabs.Count - 1;
            if (SelTabOld >= 0)
            {
                Tabs[SelTabOld].Tab.DeselectTab();
                Tabs[SelectedTab].Tab.SelectTab();
                Panel panel = Tabs[SelTabOld].Panel;
                int ExtIndex = ExtensionTabs.FindIndex(x => x.HostCtrl == panel);
                if (ExtIndex != -1)
                {
                    IExtension TheExt = ExtensionTabs[ExtIndex].Extension;
                    if (TheExt is ITab TheTab) TheTab.OnTabUnloaded();
                }
                tableLayoutPanel1.Controls.Remove(panel);
                panel = Tabs[SelectedTab].Panel;
                panel.Dock = DockStyle.Fill;
                tableLayoutPanel1.Controls.Add(panel, 0, 3);
                ExtIndex = ExtensionTabs.FindIndex(x => x.HostCtrl == panel);
                if (ExtIndex != -1)
                {
                    IExtension TheExt = ExtensionTabs[ExtIndex].Extension;
                    if (TheExt is ITab TheTab)
                    {
                        TheTab.OnTabLoaded();
                        TheTab.OnResize(panel.ClientSize.Width, panel.ClientSize.Height);
                    }
                }
                SelTabOld = SelectedTab;
            }
            closeToolStripMenuItem.Enabled = Tabs.Count != 0;
            if (Tabs.Count == 0) NewTab(home);
        }

        private void MoveLeft(int arrayPos)
        {
            int Amount = Tabs[0].Tab.Width + 5;
            for (int i = arrayPos; i< Tabs.Count; i++)
            {
                Point newpos = new Point(Tabs[i].Tab.Location.X - Amount, Tabs[i].Tab.Location.Y);
                Tabs[i].Tab.Location = newpos;
            }
            NewTabBtn.Location = new Point(NewTabBtn.Location.X - Amount, NewTabBtn.Location.Y);
            pos -= Amount;
        }

        private void CloseTab(Control caller)
        {
            if (caller == null || !(caller is Tab))
            {
                caller = Tabs[SelectedTab].Tab;
            }
            Tab CallerTab = (Tab)caller;

                int index = Tabs.FindIndex(x => x.Tab == CallerTab);
            if (index != -1)
            {
                MoveLeft(index);
                int ExtIndex = ExtensionTabs.FindIndex(x => x.HostCtrl == Tabs[index].Panel);
                if (ExtIndex != -1)
                {
                    IExtension TheExt = ExtensionTabs[ExtIndex].Extension;
                    if (TheExt is ITab TheTab)
                    {
                        TheTab.OnTabUnloaded();
                        TheTab.OnTabClosing();
                    }
                    ExtensionTabs.RemoveAt(ExtIndex);
                }
                Tabs[index].Tab.Dispose();
                Tabs[index].Panel.Dispose();
                Tabs.RemoveAt(index);
                SelectedTab = Tabs.Count - 1;
                SelectTab(SelectedTab);
                OpenTabsLabel.Text = (Tabs.Count).ToString() + " tabs open";
            }
        }

        internal Tab createTabBtn(string text, string tag)
        {
            Tab myTabSelector = new Tab { Title = text, Tag = tag };
            myTabSelector.TabClosed += CloseTab;
            myTabSelector.TabSelected += TabSelector;
            myTabSelector.ContextMenuStrip = tabContextMenu;
            return myTabSelector;
        }

        internal Panel createTab(string text = null, string tag = null)
        {
            Panel myTabPage = new Panel() { Margin = Padding.Empty, BackColor = SystemColors.Control };
            if(tag != null) myTabPage.Tag = tag;
            if(text != null) myTabPage.Text = text;
            return myTabPage;
        }

        public CancellationTokenSource SetTimeout(Action action, int millis)
        {

            var cts = new CancellationTokenSource();
            var ct = cts.Token;
            _ = Task.Run(() =>
            {
                Thread.Sleep(millis);
                if (!ct.IsCancellationRequested)
                    action();
            }, ct);

            return cts;
        }

        //ecternal launch

        private void ExtV2Ready(List<IExtension> tabs, List<IExtension> windows, List<IExtension> others)
        {
            foreach (ToolStripItem item in ExtV2Ctrl) item.Dispose();
            ExtV2Ctrl.Clear();
            LoadedExtV2 = false;
            foreach (IExtension tab in tabs)
            {
                string Name = tab.Name;
                string Id = tab.Id;
                ProcessTab(Name, Id, true);
            }

            foreach(IExtension window in windows)
            {
                string Name = window.Name;
                string Id = window.Id;
                ProcessWindow(Name, Id, true);
            }
        }

        private void ExtV1Ready(List<DummyTab> tabs, List<DummyWindow> windows)
        {
            foreach (ToolStripItem item in ExtV1Ctrl) item.Dispose();
            ExtV1Ctrl.Clear();
            LoadedExtV1 = false;
            foreach (DummyTab tab in tabs)
            {
                string Name = tab.Name;
                string Id = tab.Id;
                ProcessTab(Name, Id);
            }

            foreach (DummyWindow window in windows)
            {
                string Name = window.Name;
                string Id = window.Id;
                ProcessWindow(Name, Id);
            }
        }

        private ToolStripMenuItem CreateExtensionMenuItem(string Name, string Id, EventHandler Handler)
        {
            ToolStripMenuItem item = new ToolStripMenuItem
            {
                Text = Name,
                Tag = Id
            };

            item.Click += Handler;
            return item;
        }

        private void ProcessTab(string Name, string Id, bool IsNew = false)
        {
            ToolStripMenuItem ext = CreateExtensionMenuItem(Name, Id, Ext_Tab_Click);
            ToolStripMenuItem ext2 = CreateExtensionMenuItem(Name, Id, Ext_Tab_Click);
            ToolStripMenuItem ext3 = CreateExtensionMenuItem(Name, Id, Ext_Tab_Click);
            if (IsNew)
            {
                ExtV2Ctrl.AddRange(new[] { ext, ext2, ext3 });
                if (!LoadedExtV2)
                {
                    ToolStripSeparator sp2 = new ToolStripSeparator();
                    ToolStripMenuItem info2 = new ToolStripMenuItem() { Text = "Extensions...", Enabled = false };
                    MoreContextMenuStrip.Items.Add(sp2);
                    MoreContextMenuStrip.Items.Add(info2);
                    ExtV2Ctrl.AddRange(new ToolStripItem[] { sp2, info2 });
                    LoadedExtV2 = true;
                }
            }
            else
            {
                ExtV1Ctrl.AddRange(new[] { ext, ext2, ext3 });
                if (!LoadedExtV1)
                {
                    ToolStripSeparator sp1 = new ToolStripSeparator();
                    ToolStripMenuItem info1 = new ToolStripMenuItem() { Text = "Legacy Extensions...", Enabled = false };
                    MoreContextMenuStrip.Items.Add(sp1);
                    MoreContextMenuStrip.Items.Add(info1);
                    ExtV1Ctrl.AddRange(new ToolStripItem[] { sp1, info1 });
                    LoadedExtV1 = true;
                }
            }

            newTabToolStripMenuItem.DropDownItems.Add(ext);
            tabContextMenu.Items.Add(ext2);
            MoreContextMenuStrip.Items.Add(ext3);
            AvailTabs.Add(new string[] { Name, "NewUserTab", Id });
        }

        private void ProcessWindow(string Name, string Id, bool IsNew = false)
        {
            ToolStripMenuItem ext = CreateExtensionMenuItem(Name, Id, Ext_Click);
            if(IsNew) ExtV2Ctrl.Add(ext);
            else ExtV1Ctrl.Add(ext);
            newWindowToolStripMenuItem.DropDownItems.Add(ext);
        }

        private void Ext_Click(object sender, EventArgs e)
        {
            string tag = ((ToolStripMenuItem)sender).Tag.ToString();
            ExtMng.LaunchExtension(tag, false, home);
        }

        private void Ext_Tab_Click(object sender, EventArgs e)
        {
            string tag = ((ToolStripMenuItem)sender).Tag.ToString();
            ExtMng.LaunchExtension(tag, true, home);
        }

        public void LoadTabOld(string id, DummyTab metadata, Control tab)
        {
            string name = metadata.Name;
            string title = name + " " + (Tabs.Count + 1).ToString();
            Panel myTabPage = createTab(title, title);
            Tab myTabSelector = createTabBtn(title, title);
            ExtensionTabs.Add(new ExtensionTab { HostCtrl = myTabPage, Extension = metadata });
            AddTab(myTabPage, myTabSelector);
            myTabPage.Controls.Add(tab);
            tab.Dock = DockStyle.Fill;
        }

        public void LoadTab(string id, IntPtr tab, IExtension TheExt)
        {
            if (TheExt is ITab TheTab)
            {
                string title = TheExt.Name + " " + (Tabs.Count + 1).ToString();
                Panel myTabPage = createTab(title, title);
                SetParent(tab, myTabPage.Handle);
                Tab myTabSelector = createTabBtn(title, title);
                ExtensionTabs.Add(new ExtensionTab { HostCtrl = myTabPage, Extension = TheExt });
                myTabPage.Resize += (sender, e) =>
                {
                    TheTab.OnResize(
                        myTabPage.ClientSize.Width,
                        myTabPage.ClientSize.Height
                    );
                };
                TheTab.TitleChanged += TabTitle => { ChangeTitle(TabTitle, myTabPage); };
                TheTab.FaviconChanged += TabFavicon => { ChangeFavicon(TabFavicon, myTabPage, true); };
                TheTab.OnResize(myTabPage.ClientSize.Width, myTabPage.ClientSize.Height);
                AddTab(myTabPage, myTabSelector);
            }
            if (TheExt is IHistory ExtHistory)
            {
                ExtHistory.HistoryNewEntry += HistoryEntry => { ExtMng.AddHistory(HistoryEntry, TheExt); };
            }
        }

        internal void NewIETab(string url, Panel tab)
        {
            string title = "IETab " + (Tabs.Count + 1).ToString();
            tab.Text = title;
            tab.Tag = title;
            IEWebview newTab = new IEWebview(url, this);
            Tab myTabSelector = createTabBtn(title, title);
            AddTab(tab, myTabSelector);
            tab.Controls.Add(newTab);
            newTab.Dock = DockStyle.Fill;
            newTab.TitleChanged += ChangeTitle;
            newTab.HistoryNewEntry += AppendHistory;
            newTab.FaviconChanged += ChangeFavicon;
        }

        internal void NewChromiumTab(string url, Panel tab)
        {
            string title = "ChrTab " + (Tabs.Count + 1).ToString();
            tab.Text = title;
            tab.Tag = title;
            ChromeWebview ChromeTab = new ChromeWebview(url);
            Tab myTabSelector = createTabBtn(title, title);
            AddTab(tab, myTabSelector);
            tab.Controls.Add(ChromeTab);
            ChromeTab.Dock = DockStyle.Fill;
            ChromeTab.TitleChanged += ChangeTitle;
            ChromeTab.HistoryNewEntry += AppendHistory;
            ChromeTab.FaviconChanged += ChangeFavicon;
        }

        internal void NewFileTab(string path, Panel tab)
        {
            string title = "FileTab " + (Tabs.Count + 1).ToString();
            tab.Text = title;
            tab.Tag = title;
            FileTab newTab;
            Tab myTabSelector = createTabBtn(title, title);
            if (path != "NewFile") { newTab = new FileTab(path); }
            else newTab = new FileTab();
            AddTab(tab, myTabSelector);
            tab.Controls.Add(newTab);
            newTab.Dock = DockStyle.Fill;
            newTab.TitleChanged += ChangeTitle;
            newTab.NewTab += OpenNewTab;
        }

        public void ChangeTitle(string title, Control caller)
        {
            if (caller.InvokeRequired)
            {
                caller.Invoke(new Action(() => ChangeTitle(title, caller)));
                return;
            }
            caller.Text = title;
            int index = -1;
            for (int i = 0; i < Tabs.Count; i++)
            {
                if (Tabs[i].Panel == caller || Tabs[i].Panel.Contains(caller))
                {
                    index = i;
                    break;
                }
            }
            if (index >= 0) Tabs[index].Tab.setTitle(title);
        }

        public void OpenNewTab(string url, string type, Control caller)
        {
            NewTab(url, type);
        }

        public void AppendHistory(string url, DateTime time, Control caller)
        {
            Common.AppendHistory(url, time, caller);
        }

        public void ChangeFavicon(string url, Control caller, bool update)
        {
            if (caller.InvokeRequired)
            {
                caller.Invoke(new Action(() => ChangeFavicon(url, caller, update)));
                return;
            }
            int index = -1;
            for (int i = 0; i < Tabs.Count; i++)
            {
                if (Tabs[i].Panel == caller || Tabs[i].Panel.Contains(caller))
                {
                    index = i;
                    break;
                }
            }
            if (index >= 0)
            {
                if (url.Length > 0)
                    Tabs[index].Tab.setFavicon(url);
                else
                    Tabs[index].Tab.clearFavicon();
            }
        }

        private void CloseToolStripMenuItem_Click(object sender, EventArgs e) => CloseTab(null);
        private void ExitToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox aboutBox = new AboutBox();
            aboutBox.ShowDialog();
        }

        private void OptionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Options settings = new Options();
            settings.Show();
        }

        private void CreateTab_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => NewTab(home);
        private void IETabToolStripMenuItem_Click(object sender, EventArgs e) => NewTab(home);
        private void FileTabToolStripMenuItem1_Click(object sender, EventArgs e) => NewTab("NewFile", "FileTab");
        private void NewChromeTabToolStripMenuItem_Click(object sender, EventArgs e) => NewTab(home, "ChromiumTab");

        private void ChromiumWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChromeBrowser chrome = new ChromeBrowser();
            chrome.Show();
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

        private void ExitToolStripMenuItem_Click_1(object sender, EventArgs e) => Application.Exit();
        private void NewTab_Click(object sender, EventArgs e) => NewTab("");

        public void NewTab(string URL, string TabType = null)
        {
            if (String.IsNullOrEmpty(URL)) URL = home;
            string NewTabType = Properties.Settings.Default.DefaultNewTab;
            if (TabType != null) NewTabType = TabType;
            if (NewTabType != null)
            {
                if (OpenTabs <= 5 || Tabs.Count < 2)
                {
                    Panel myTabPage = createTab();
                    switch (NewTabType)
                    {
                        case ("IETab"): NewIETab(URL, myTabPage); break;
                        case ("ChromiumTab"): NewChromiumTab(URL, myTabPage); break;
                        case ("FileTab"): NewFileTab(URL, myTabPage); break;
                        default:
                            Options options = new Options();
                            if (MessageBox.Show("The current setting for default new tab is invalid! Do you want to go to options and set it to accepted value?", "Invalid setting!", MessageBoxButtons.YesNo) == DialogResult.Yes) options.Show();
                            break;
                    }
                    OpenTabsLabel.Text = Tabs.Count.ToString() + " tabs open";
                    OpenTabs++;
                    if (Tabs.Count >= 2)
                    {
                        var timeout = SetTimeout(() =>
                        {
                            if (OpenTabs > 1) OpenTabs--;
                        }, 1000);
                    }
                    else OpenTabs = 0;
                }
                else MessageBox.Show("Too many tabs opened in a second. Press OK and try again", "Too many tabs opened in a second");
            }
        }

        private void OpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog
            {
                Title = "Open file...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Html files (*.htm, *.html)|*.htm; *.html|Text files (*.txt)|*.txt",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (fd.ShowDialog() == DialogResult.OK)
            {
                StartArgsHandler(fd.FileName);
            }
        }

        private void MdiparentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MDIParent1 mdiParent = new MDIParent1();
            mdiParent.Show();
        }

        private void Go_Click(object sender, EventArgs e) => NewTab(textBox1.Text);
        private void Search_Click(object sender, EventArgs e) => NewTab(defaultsearch + textBox2.Text);

        private void More1_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);
            MoreContextMenuStrip.Show(ptLowerLeft);
        }

        private void More2_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);
            SearchContextMenuStrip.Show(ptLowerLeft);
        }

        private void IETabToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            String Url;
            if (String.IsNullOrEmpty(textBox1.Text)) Url = home;
            else Url = textBox1.Text;
            NewTab(Url, "IETab");
        }

        private void ChromiumTabToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String Url;
            if (String.IsNullOrEmpty(textBox1.Text)) Url = home;
            else Url = textBox1.Text;
            NewTab(Url, "ChromiumTab");
        }

        private void FileTabToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String Path = null;
            if (!String.IsNullOrEmpty(textBox1.Text)) Path = textBox1.Text;
            NewTab(Path, "FileTab");
        }

        private void BrowseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog
            {
                Title = "Open file...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Html files (*.htm, *.html)|*.htm; *.html|Text files (*.txt)|*.txt",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (fd.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = fd.FileName;
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter) NewTab(textBox1.Text);
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter) NewTab(defaultsearch + textBox2.Text);
        }

        private void TextEditWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileEdit fedit = new FileEdit();
            fedit.Show();
        }

        private void TabbedWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BrowserCS wbcs = new BrowserCS();
            wbcs.Show();
        }

        private void ScriptErrorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExtMng.ShowExtLog();
        }

        private void NewIEInstanceactualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IEWindow NewIE = new IEWindow();
            NewIE.OpenIE();
        }

        private void DoSearch_Click(object sender, EventArgs e)
        {
            NewTab(((ToolStripItem)sender).Text + textBox2.Text);
        }

        private void HistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Common.ShowHistory();
        }

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //IEWebview.Save();
        }
    }
}
