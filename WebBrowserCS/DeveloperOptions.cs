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

namespace WebBrowserCS
{
    public partial class DeveloperOptions : Form
    {
        BrowserCS mainBrowser;

        public DeveloperOptions(BrowserCS host = null)
        {
            if (host != null) mainBrowser = host;
            else mainBrowser = new BrowserCS();
            mainBrowser.FormClosing += MainBrowser_FormClosing;
            InitializeComponent();
        }

        private void MainBrowser_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Close();
        }

        private void DeveloperOptions_Load(object sender, EventArgs e)
        {
            DialogResult ds =
                MessageBox.Show("This menu is only designed for developers." + Environment.NewLine +
                "Messing with settings in here WILL mess your browser!" + Environment.NewLine +
                "Do you want to continue?",
                "These settings WILL void your warranty!",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (ds != DialogResult.Yes) FormClose();
            else
            {
                OLHomepageTextBox.Text = Properties.Settings.Default.OLHome;
                BrowserPrefixTextBox.Text = Properties.Settings.Default.BrowserPrefix;
                string extensions = Properties.Settings.Default.EnabledExt;
                string[] exts = extensions.Split(',');
                if (exts.Contains("ExtV1")) ExtV1CheckBox.Checked = true;
                if (exts.Contains("ExtV2")) ExtV2CheckBox.Checked = true;
            }
        }

        private void LoadExtV1_Click(object sender, EventArgs e)
        {
            mainBrowser.ExtLoadOld.LoadExtensions();
        }

        private void LoadExtV2_Click(object sender, EventArgs e)
        {
            mainBrowser.ExtLoad.LoadExtensions();
            LoadExtensions();
        }

        private void LoadExtensions()
        {
            ExtV2ListView.Items.Clear();
            List<IExtension> extensions = mainBrowser.ExtLoad.extensions;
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
            mainBrowser.Show();
            mainBrowser.BringToFront();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            FormClose();
        }

        private void FormClose()
        {
            mainBrowser.Close();
            this.Close();
        }

        private void AddHist_Click(object sender, EventArgs e)
        {
            if(HistEntryNumericUpDown.Value > 0)
            {
                if (!string.IsNullOrEmpty(HistEntryTextBox.Text))
                {
                    for(int i = 0; i < HistEntryNumericUpDown.Value; i++)
                    {
                        mainBrowser.AppendHistory(HistEntryTextBox.Text, DateTime.Now, this);
                    }
                }
            }
        }

        private void EraseAllHist_Click(object sender, EventArgs e)
        {
            MainHistory hist = new MainHistory(mainBrowser);
            hist.EraseAllHistory(sender, e);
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
    }
}
