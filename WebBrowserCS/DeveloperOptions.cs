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
                textBox1.Text = Properties.Settings.Default.OLHome;
                textBox2.Text = Properties.Settings.Default.BrowserPrefix;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            mainBrowser.ExtLoadOld.LoadExtensions();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            mainBrowser.ExtLoad.LoadExtensions();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            mainBrowser.Show();
            mainBrowser.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormClose();
        }

        private void FormClose()
        {
            mainBrowser.Close();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if(numericUpDown1.Value > 0)
            {
                if (!string.IsNullOrEmpty(textBox3.Text))
                {
                    for(int i = 0; i < numericUpDown1.Value; i++)
                    {
                        mainBrowser.AppendHistory(textBox3.Text, DateTime.Now, this);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MainHistory hist = new MainHistory(mainBrowser);
            hist.EraseAllHistory(sender, e);
        }
    }
}
