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
    public partial class SCRErrorIE : Form
    {
        TextBox textBox1 = new TextBox() { Multiline = true, ScrollBars = ScrollBars.Vertical };
        DateTime time = new DateTime();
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
        public void Clrlog(bool native = false)
        {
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
        public ListViewItem SetText(string time, string desc, string text)
        {
            string[] row = { desc, text };
            ListViewItem listViewItem = new ListViewItem(time);
            listViewItem.SubItems.AddRange(row);
            return listViewItem;
        }

        public SCRErrorIE()
        {
            InitializeComponent();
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
            if (!LogLayoutPanel.Controls.Contains(textBox1))
            {
                if (LogList.SelectedItems.Count > 0)
                {
                    LogLayoutPanel.SetColumnSpan(LogList, 1);
                    LogLayoutPanel.Controls.Add(textBox1, 1, 1);
                    textBox1.Multiline = true;
                    textBox1.Dock = DockStyle.Fill;
                    textBox1.Text = LogList.SelectedItems[0].SubItems[LogList.SelectedItems[0].SubItems.Count - 1].Text;
                }
            }
            else
            {
                LogLayoutPanel.Controls.Remove(textBox1);
                LogLayoutPanel.SetColumnSpan(LogList, 2);
            }
        }

        private void ClearTextBox()
        {
            if (LogLayoutPanel.Controls.Contains(textBox1))
            {
                LogLayoutPanel.Controls.Remove(textBox1);
                LogLayoutPanel.SetColumnSpan(LogList, 2);
            }
        }

        private void SCRErrorIE_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Escape) ClearTextBox();
        }
    }
}
