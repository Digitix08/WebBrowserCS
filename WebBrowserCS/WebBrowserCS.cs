using IGExtensionCS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.controls;
using WebBrowserCS.CtrlObj;
using WebBrowserCS.Extensions;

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
        IGNetworkHandler igNet = new IGNetworkHandler();
        ExtensionLoader ExtLoadOld;
        ExtensionLoaderNew ExtLoad;
        MainHistory History;
        public EXTLogger ExtLog;
        public List<string[]> AvailTabs = new List<string[]>();
        List<TabContent> Tabs = new List<TabContent>();
        List<ExtensionTab> ExtensionTabs = new List<ExtensionTab>();

        public BrowserCS()
        {
            InitializeComponent();
            Search1.Text = Properties.Settings.Default.Search1;
            Search2.Text = Properties.Settings.Default.Search2;
            Search3.Text = Properties.Settings.Default.Search3;
            Search4.Text = Properties.Settings.Default.Search4;
            Search5.Text = Properties.Settings.Default.Search5;
            defaultsearch = System.Convert.ToString(Properties.Settings.Default.DefaultSearch);
            History = new MainHistory(this);
            ExtLoadOld = new ExtensionLoader(this);
            ExtLoad = new ExtensionLoaderNew(this);
            ExtLog = new EXTLogger();
            AddTab(Tab0, tabSelect0);
            tabSelect0.setData("Start page");
            tabSelect0.SelectTab();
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
            OLCheck();
            switch (defaultsearch) {
                case "4": defaultsearch = Properties.Settings.Default.Search1; break;
                case "3": defaultsearch = Properties.Settings.Default.Search2; break;
                case "2": defaultsearch = Properties.Settings.Default.Search3; break;
                case "1": defaultsearch = Properties.Settings.Default.Search4; break;
                case "0": defaultsearch = Properties.Settings.Default.Search5; break;
                default: break;
            }

            AvailTabs.Add(new string[] { newTabToolStripMenuItem.DropDownItems[0].Text, "NewIETab" });
            AvailTabs.Add(new string[] { newTabToolStripMenuItem.DropDownItems[1].Text, "NewChromiumTab" });
            ExtLoad.LoadExtensions(); //add old for loader to load old extensions
            SelectTab(Tabs.Count - 1);
        }

        private async void OLCheck()
        {/*
            string result = await igNet.Check_mode(home);
            if (igNet.Check_mode(home) != "false")
                home = igNet.Check_mode(home);*/
        }

        private void StartArgsHandler(string Args)
        {
            if (Args.Contains("StartIE")) IERedirect();
            if ((Args.IndexOf("\\") != -1 && Path.GetExtension(Args) != null) || Args.Contains("http"))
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
            tableLayoutPanel1.Controls.Remove(tableLayoutPanel1.GetControlFromPosition(0, 2));
            tableLayoutPanel1.Controls.Add(pnl, 0, 2);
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
                tableLayoutPanel1.Controls.Add(panel, 0, 2);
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
            toolStripMenuItem1.Enabled = Tabs.Count != 0;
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
            if (caller != null && caller is Tab CallerTab) //erase the given tag
            {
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
            else //erase the selected tab
            {
                TabContent toErase = Tabs[SelectedTab];
                if (toErase != null) //erase the given tag
                {
                    MoveLeft(Tabs.IndexOf(toErase));
                    int ExtIndex = ExtensionTabs.FindIndex(x => x.HostCtrl == toErase.Panel);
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
                    toErase.Tab.Dispose();
                    toErase.Panel.Dispose();
                    Tabs.Remove(toErase);
                    SelectedTab = Tabs.Count - 1;
                    if(SelectedTab >= 0) SelectTab(SelectedTab);
                    OpenTabsLabel.Text = (Tabs.Count).ToString() + " tabs open";
                }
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

        public CancellationTokenSource SetTimeout(Action action, int millis)
        {

            var cts = new CancellationTokenSource();
            var ct = cts.Token;
            _ = Task.Run(() => {
                Thread.Sleep(millis);
                if (!ct.IsCancellationRequested)
                    action();
            }, ct);

            return cts;
        }

        //ecternal launch
        public void ProcessTab(string Name, string Tag, string[] args, bool isNew = false)
        {
            ToolStripMenuItem ext = new ToolStripMenuItem { Text = Name, Tag = Tag };
            ToolStripMenuItem ext2 = new ToolStripMenuItem { Text = Name, Tag = Tag };
            ToolStripMenuItem ext3 = new ToolStripMenuItem { Text = Name, Tag = Tag };
            if (!isNew) { ext.Click += Ext_Tab_Click; ext2.Click += Ext_Tab_Click; ext3.Click += Ext_Tab_Click; }
            else { ext.Click += Ext_Tab_Click_New; ext2.Click += Ext_Tab_Click_New; ext3.Click += Ext_Tab_Click_New; }
            newTabToolStripMenuItem.DropDownItems.Add(ext);
            tabContextMenu.Items.Add(ext2);
            MoreContextMenuStrip.Items.Add(ext3);
            AvailTabs.Add(new string[] { ext.Text, "NewUserTab", args[1] });
        }

        public void ProcessWindow(string Name, string Tag, string[] args, bool isNew = false)
        {
            ToolStripMenuItem ext = new ToolStripMenuItem { Text = Name, Tag = Tag };
            newWindowToolStripMenuItem.DropDownItems.Add(ext);
            if (isNew) ext.Click += Ext_Click_New;
            else ext.Click += Ext_Click;
        }

        private void Ext_Click(object sender, EventArgs e)
        {
            string tag = ((ToolStripMenuItem)sender).Tag.ToString();
            ExtLoadOld.LaunchExtension(tag, ((ToolStripMenuItem)sender).Text, false, home);
        }

        private void Ext_Tab_Click(object sender, EventArgs e)
        {
            string tag = ((ToolStripMenuItem)sender).Tag.ToString();
            ExtLoadOld.LaunchExtension(tag, ((ToolStripMenuItem)sender).Text, true, home);
        }

        private void Ext_Click_New(object sender, EventArgs e)
        {
            string tag = ((ToolStripMenuItem)sender).Tag.ToString();
            ExtLoad.LaunchExtension(tag, false, home);
        }

        private void Ext_Tab_Click_New(object sender, EventArgs e)
        {
            string tag = ((ToolStripMenuItem)sender).Tag.ToString();
            ExtLoad.LaunchExtension(tag, true, home);
        }

        public void LoadTabOld(UserControl tab, string[] args, string name)
        {
            Panel myTabPage = new Panel() { Dock = DockStyle.Fill };
            string title = name + " " + (Tabs.Count + 1).ToString();
            Tab myTabSelector = createTabBtn(title, title);
            AddTab(myTabPage, myTabSelector);
            myTabPage.Text = title;
            myTabPage.Tag = title;
            DummyExtension extension = new DummyExtension { Name = name, Title = name, DllName = args[0], ClassName = args[1] };
            ExtensionTabs.Add(new ExtensionTab { HostCtrl = myTabPage, Extension = extension});
            myTabPage.Controls.Add(tab);
            tab.Dock = DockStyle.Fill;
        }

        public void LoadTab(IntPtr tab, IExtension TheExt)
        {
            if (TheExt is ITab TheTab)
            {
                Panel myTabPage = new Panel();
                SetParent(tab, myTabPage.Handle);
                string title = TheExt.Name + " " + (Tabs.Count + 1).ToString();
                Tab myTabSelector = createTabBtn(title, title);
                ExtensionTabs.Add(new ExtensionTab { HostCtrl = myTabPage, Extension = TheExt });
                myTabPage.Tag = title;
                myTabPage.Text = title;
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
                ExtHistory.HistoryNewEntry += HistoryEntry => { ExtLoad.AddHistory(HistoryEntry, TheExt); };
            }
        }

        internal void NewIETab(string url, Panel tab)
        {
            string title = "IETab " + (Tabs.Count + 1).ToString();
            tab.Text = title;
            tab.Tag = title;
            IEwebview newTab = new IEwebview(url, this);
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
            History.Add(url, caller, time);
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

        private void CloseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseTab(null);
        }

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
            if(String.IsNullOrEmpty(URL))URL = home;
            string NewTabType = Properties.Settings.Default.DefaultNewTab;
            if (TabType != null) NewTabType = TabType;
            if (NewTabType != null)
            {
                if (OpenTabs <= 5)
                {
                    Panel myTabPage = new Panel();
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
                    var timeout = SetTimeout(() =>
                    {
                        if (OpenTabs > 1) OpenTabs--;
                    }, 1000);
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

        private void mdiparentToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void iETabToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            String Url;
            if (String.IsNullOrEmpty(textBox1.Text)) Url = home;
            else Url = textBox1.Text;
            NewTab(Url, "IETab");
        }

        private void chromiumTabToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String Url;
            if (String.IsNullOrEmpty(textBox1.Text)) Url = home;
            else Url = textBox1.Text;
            NewTab(Url, "ChromiumTab");
        }

        private void fileTabToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String Path = null;
            if (!String.IsNullOrEmpty(textBox1.Text))Path = textBox1.Text;
            NewTab(Path, "FileTab");
        }

        private void browseToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void textEditWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileEdit fedit = new FileEdit();
            fedit.Show();
        }

        private void tabbedWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BrowserCS wbcs = new BrowserCS();
            wbcs.Show();
        }

        private void scriptErrorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExtLog.Show();
        }

        private void NewIEInstanceactualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IEWindow NewIE = new IEWindow();
            NewIE.OpenIE();
        }

        private void HistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            History.Show();
        }

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //IEwebview.Save();
        }
    }
}
