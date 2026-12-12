using IGExtensionCS;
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

namespace WebBrowserCS
{
    public partial class DeveloperOptions : Form
    {
        Form mainBrowser;
        CommonBrowser browser;
        bool browserReady = false;
        bool isClosing = false;
        bool warned = false;

        public DeveloperOptions(CommonBrowser host)
        {
            browser = host;
            browser.ExtMng.ExtV2Ready += (t, w, o) => { LoadExtensions(); };
            mainBrowser = host.GetForm();
            if (mainBrowser != null)
            {
                browserReady = true;
                mainBrowser.FormClosing += MainBrowser_FormClosing;
            }
            InitializeComponent();
        }

        private void MainBrowser_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Close();
        }

        private void DeveloperOptions_Load(object sender, EventArgs e)
        {
            ShowWarn();
        }

        private void ShowWarn()
        {
            if (!warned)
            {
                DialogResult ds = MessageBox.Show("This menu is only designed for developers." + Environment.NewLine +
                    "Messing with settings in here WILL mess your browser!" + Environment.NewLine +
                    "Do you want to continue?",
                    "These settings WILL void your warranty!",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (ds != DialogResult.Yes) { FormClose(); return; }
                else warned = true;
            }
            if (!warned) return;

            OLHomepageTextBox.Text = Properties.Settings.Default.OLHome;
            BrowserPrefixTextBox.Text = Properties.Settings.Default.BrowserPrefix;
            string extensions = Properties.Settings.Default.EnabledExt;
            string[] exts = extensions.Split(',');
            if (exts.Contains("ExtV1")) ExtV1CheckBox.Checked = true;
            if (exts.Contains("ExtV2")) ExtV2CheckBox.Checked = true;
            mainBrowser = browser.GetForm();
            if (mainBrowser != null)
            {
                browserReady = true;
                mainBrowser.FormClosing += MainBrowser_FormClosing;
            }
        }

        private void LoadExtV1_Click(object sender, EventArgs e)
        {
            browser.ExtMng.LoadExtV1();
        }

        private void LoadExtV2_Click(object sender, EventArgs e)
        {
            browser.ExtMng.LoadExtV2();
        }

        private void LoadExtensions()
        {
            ExtV2ListView.Items.Clear();
            List<IExtension> extensions = new List<IExtension>();
            extensions.AddRange(browser.ExtMng.ExtV2Tabs);
            extensions.AddRange(browser.ExtMng.ExtV2Windows);
            extensions.AddRange(browser.ExtMng.ExtV2Others);
            foreach (IExtension extension in extensions)
            {
                ListViewItem itm = new ListViewItem() { Text = extension.Id };
                string[] itms = new string[] { extension.Name, extension.Author, extension.Version, extension.MinVersion };
                itm.SubItems.AddRange(itms);
                ExtV2ListView.Items.Add(itm);
            }
        }

        private void ShowBrowser_Click(object sender, EventArgs e)
        {
            if (!browserReady)
            {
                mainBrowser.Show();
                mainBrowser.BringToFront();
            }
            else MessageBox.Show("No MainBrowser ready!");
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            FormClose();
        }

        private void FormClose()
        {
            mainBrowser = browser.GetForm();
            if (mainBrowser != null)
            {
                if (mainBrowser.Visible != true)
                {
                    mainBrowser.Close();
                    isClosing = true;
                    this.Close();
                }
                else this.Visible = false;
            }
            else
            {
                isClosing = true;
                this.Close();
            }
        }

        private void AddHist_Click(object sender, EventArgs e)
        {
            if(HistEntryNumericUpDown.Value > 0)
            {
                if (!string.IsNullOrEmpty(HistEntryTextBox.Text))
                {
                    for(int i = 0; i < HistEntryNumericUpDown.Value; i++)
                    {
                        browser.AppendHistory(HistEntryTextBox.Text, DateTime.Now, this);
                    }
                }
            }
        }

        private void EraseAllHist_Click(object sender, EventArgs e)
        {
            browser.History.EraseAllHistory(sender, e);
        }

        private void ReloadListView_Click(object sender, EventArgs e)
        {
            LoadExtensions();
        }

        private void Apply_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.OLHome = OLHomepageTextBox.Text;
            Properties.Settings.Default.BrowserPrefix = BrowserPrefixTextBox.Text;
            string exts = "";
            if (ExtV1CheckBox.Checked) exts += "ExtV1";
            if (ExtV1CheckBox.Checked && ExtV2CheckBox.Checked) exts += ",";
            if (ExtV2CheckBox.Checked) exts += "ExtV2";
            Properties.Settings.Default.EnabledExt = exts;
            Properties.Settings.Default.Save();
            MessageBox.Show("For most of these settings to apply, a restart is required.",
                "Restart needed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void DeveloperOptions_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isClosing)
            {
                e.Cancel = true;
                FormClose();
            }
        }

        private void DeveloperOptions_VisibleChanged(object sender, EventArgs e)
        {
            if (((Control)sender).Visible)ShowWarn();
        }
    }
}
