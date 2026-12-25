using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebBrowserCS.IEMode
{
    public partial class SCRErrorIEControl : UserControl
    {
        IEWebview webview = null;
        IEWindow standalone = null;
        TextBox textBox1 = new TextBox() { Multiline = true };
        DateTime time = new DateTime();
        public void SendData(bool JSDisabled)
        {
            disableJS.Checked = JSDisabled;
            string JStatus = "Browser has JS ";
            if (JSDisabled) JStatus += "enabled";
            else JStatus += "enabled";
            info(JStatus);
        }

        public void log(string s)
        {
            time = DateTime.Now;
            GetText(time.ToString(), s);
        }
        public void info(string s)
        {
            string[] row = { s };
            var listViewItem = LogList.Items.Add("Info:");
            listViewItem.SubItems.AddRange(row);
            listViewItem.BackColor = Color.Aqua;
        }
        public void warn(string s)
        {
            string[] row = { s };
            var listViewItem = LogList.Items.Add("Warn:");
            listViewItem.SubItems.AddRange(row);
            listViewItem.BackColor = Color.Orange;
        }
        public void error(string s)
        {
            string[] row = { s };
            var listViewItem = LogList.Items.Add("ERROR:");
            listViewItem.SubItems.AddRange(row);
            listViewItem.BackColor = Color.Red;
            listViewItem.ForeColor = Color.White;
        }
        public void LogError(string page, string row, string column, string error, string text)
        {
            string errorText = "Page:" + Environment.NewLine
                + page + Environment.NewLine
                + "Row: " + row + Environment.NewLine
                + "Character: " + column + Environment.NewLine
                + "Error Code: " + error + Environment.NewLine
                + "Description: " + text;
            string[] line = { text, errorText };
            var listViewItem = LogList.Items.Add("Script Error");
            listViewItem.SubItems.AddRange(line);
            listViewItem.BackColor = Color.Red;
            listViewItem.ForeColor = Color.White;
        }
        public void LogNaviChange(string page)
        {
            string[] line = { page };
            var listViewItem = LogList.Items.Add("Navigated");
            listViewItem.SubItems.AddRange(line);
        }
        public void GetText(string desc, string text)
        {
            string[] row = { text };
            var listViewItem = LogList.Items.Add(desc);
            listViewItem.SubItems.AddRange(row);
        }

        public SCRErrorIEControl(IEWebview ieW = null, IEWindow ieS = null)
        {
            InitializeComponent();
            if (ieW != null) webview = ieW;
            if (ieS != null) standalone = ieS;
        }

        private void SCRErrorIE_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                this.Hide();
                e.Cancel = true;
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            LogList.Items.Clear();
        }
        private void LogList_KeyUp(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return) GetItem(); }
        private void LogList_DoubleClick(object sender, EventArgs e) => GetItem();
        private void LogList_Click(object sender, EventArgs e) => ClearTextBox();
        private void GetItem()
        {
            if (!ScrErrorPanel.Controls.Contains(textBox1))
            {
                if (LogList.SelectedItems.Count > 0)
                {
                    ScrErrorPanel.SetColumnSpan(LogList, 2);
                    ScrErrorPanel.Controls.Add(textBox1, 2, 0);
                    textBox1.Multiline = true;
                    textBox1.Dock = DockStyle.Fill;
                    textBox1.Text = LogList.SelectedItems[0].SubItems[LogList.SelectedItems[0].SubItems.Count - 1].Text;
                }
            }
            else
            {
                ScrErrorPanel.Controls.Remove(textBox1);
                ScrErrorPanel.SetColumnSpan(LogList, 3);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (webview != null) webview.SetJSErrState(disableJS.Checked);
            if (standalone != null) standalone.SetJSErrState(disableJS.Checked);
        }

        private void disableErrorLog_CheckedChanged(object sender, EventArgs e)
        {
            if (webview != null) webview.SetCLogState(disableJS.Checked);
            if (standalone != null) standalone.SetCLogState(disableJS.Checked);
        }

        private void ClearTextBox()
        {
            if (ScrErrorPanel.Controls.Contains(textBox1))
            {
                ScrErrorPanel.Controls.Remove(textBox1);
                ScrErrorPanel.SetColumnSpan(LogList, 3);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                ClearTextBox();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
