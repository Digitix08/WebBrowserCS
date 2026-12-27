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
        TextBox textBox1 = new TextBox() { Multiline = true, ScrollBars = ScrollBars.Vertical };
        DateTime time = new DateTime();
        public void SendData(bool JSDisabled)
        {
            disableJS.Checked = JSDisabled;
            string JStatus = "Browser has JS ";
            if (JSDisabled) JStatus += "enabled";
            else JStatus += "enabled";
            Info(JStatus);
        }

        string DateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff";

        public void Log(string s)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Log", s);
            LogList.Items.Add(item);
        }
        public void Info(string s)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Info", s);
            item.BackColor = Color.Aqua;
            LogList.Items.Add(item);
        }
        public void Warn(string s)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Warn", s);
            item.BackColor = Color.Orange;
            LogList.Items.Add(item);
        }
        public void Error(string s)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "ERROR", s);
            item.BackColor = Color.Red;
            item.ForeColor = Color.White;
            LogList.Items.Add(item);
        }
        public void Deblog(string s)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Debug", s);
            item.BackColor = Color.LightSlateGray;
            item.ForeColor = Color.White;
            LogList.Items.Add(item);
        }
        public void Clrlog(bool native = false) {
            LogList.Items.Clear();
            if (!native) Info("Console was cleared");
        }
        public void LogNaviChange(string page)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Navigated", page);
            item.BackColor = Color.Aqua;
            LogList.Items.Add(item);
        }
        public void LogError(string page, string row, string column, string error, string text)
        {
            string errorText = "Page:" + Environment.NewLine
                + page + Environment.NewLine
                + "Row: " + row + Environment.NewLine
                + "Character: " + column + Environment.NewLine
                + "Error Code: " + error + Environment.NewLine
                + "Description: " + text;
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Script Error", text);
            item.SubItems.Add(errorText);
            item.BackColor = Color.Red;
            item.ForeColor = Color.White;
            LogList.Items.Add(item);
        }
        private void CopyListViewAsCSV(ListView listView)
        {
            StringBuilder csv = new StringBuilder();

            // Header
            for (int i = 0; i < listView.Columns.Count; i++)
            {
                if (i > 0) csv.Append(",");
                csv.Append(EscapeCSV(listView.Columns[i].Text));
            }
            csv.AppendLine();

            // Rows
            foreach (ListViewItem item in listView.Items)
            {
                for (int i = 0; i < item.SubItems.Count; i++)
                {
                    if (i > 0) csv.Append(",");
                    csv.Append(EscapeCSV(item.SubItems[i].Text));
                }
                csv.AppendLine();
            }

            Clipboard.SetText(csv.ToString());
        }

        private string EscapeCSV(string value)
        {
            if (value.Contains("\"") || value.Contains(",") ||
                value.Contains("\r") || value.Contains("\n"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
        public ListViewItem SetText(string time, string desc, string text)
        {
            string[] row = { desc, text };
            ListViewItem listViewItem = new ListViewItem(time);
            listViewItem.SubItems.AddRange(row);
            return listViewItem;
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

        private void Clear_Click(object sender, EventArgs e) => Clrlog(true);
        private void LogList_KeyUp(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return) GetItem(); }
        private void LogList_DoubleClick(object sender, EventArgs e) => GetItem();
        private void LogList_Click(object sender, EventArgs e) => ClearTextBox();
        private void GetItem()
        {
            if (!ScrErrorPanel.Controls.Contains(textBox1))
            {
                if (LogList.SelectedItems.Count > 0)
                {
                    ScrErrorPanel.SetColumnSpan(LogList, 1);
                    ScrErrorPanel.Controls.Add(textBox1, 1, 0);
                    ScrErrorPanel.SetColumnSpan(textBox1, 2);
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

        private void disableErrorLog_Click(object sender, EventArgs e)
        {
            CopyListViewAsCSV(LogList);
        }
    }
}
