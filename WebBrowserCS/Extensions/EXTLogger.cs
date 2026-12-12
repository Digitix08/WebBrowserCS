using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebBrowserCS.Extensions
{
    public partial class EXTLogger : Form
    {
        public EXTLogger()
        {
            InitializeComponent();
        }

        TextBox textBox1 = new TextBox() { Multiline = true, ScrollBars = ScrollBars.Vertical };
        DateTime time = new DateTime();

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
        public void log(string entry)
        {
            int newline = entry.IndexOf(Environment.NewLine);
            string shortLog = newline >= 0 ? entry.Substring(0, newline) : entry;
            string[] line = { shortLog, entry };
            var listViewItem = LogList.Items.Add("Log");
            listViewItem.SubItems.AddRange(line);
        }
        public void GetText(string desc, string text)
        {
            string[] row = { text };
            var listViewItem = LogList.Items.Add(desc);
            listViewItem.SubItems.AddRange(row);
        }

        private void SCRErrorIE_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                this.Hide();
                e.Cancel = true;
            }
        }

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

        private void Clear_Click(object sender, EventArgs e)
        {
            LogList.Items.Clear();
        }

        private void ClearTextBox()
        {
            if (LogLayoutPanel.Controls.Contains(textBox1))
            {
                LogLayoutPanel.Controls.Remove(textBox1);
                LogLayoutPanel.SetColumnSpan(LogList, 2);
            }
        }

        private void EXTLogger_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Escape) ClearTextBox();
        }
    }
}
