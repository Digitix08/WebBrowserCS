using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebBrowserCS.CtrlObj;

namespace WebBrowserCS
{
    public partial class MainHistory : Form
    {
        private readonly DataClass Dbtools = new DataClass();
        private readonly CommonBrowser MainWindow;
        private const string HistQueryAdd = "INSERT INTO history (date_time, website, browser_eng) VALUES ('{0}', '{1}', '{2}') Returning id";
        private const string HistQueryRead = "SELECT id, date_time, website, browser_eng FROM history ORDER BY date_time DESC";
        private const string HistQueryDelete = "DELETE FROM history WHERE id {0}";
        public MainHistory(CommonBrowser sender)
        {
            InitializeComponent();
            MainWindow = sender;
            LoadHistoryData();
        }

        private void LoadHistoryData() {
            DataTable dt = Dbtools.SelectQuery(HistQueryRead);
            foreach (DataRow row in dt.Rows)
            {
                string id = row["id"].ToString();
                string date = row["date_time"].ToString();
                string url = row["website"].ToString();
                string browser = row["browser_eng"].ToString();
                string dateACT = DateTime.Parse(date).ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                AppendText(id, dateACT, url, browser);
            }
        }

        public void Add(string url, Control sender, DateTime time)
        {
            
            string date = time.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            string[] histData = new string[] { date, url, sender.Name };
            DataTable result = Dbtools.SelectQuery(HistQueryAdd, histData);
            if (result == null)
                MessageBox.Show("write failed ()");
            else
            {
                string id = result.Rows[0]["id"].ToString();
                InsText(id, time.ToString(), url, sender.Name);
            }
        }
        public void InsText(string id, string desc, string text, string senderName)
        {
            string[] row = { text, senderName, id };
            var listViewItem = HistView.Items.Insert(0, desc);
            listViewItem.SubItems.AddRange(row);
        }

        public void AppendText(string id, string desc, string text, string senderName)
        {
            string[] row = { text, senderName, id };
            var listViewItem = HistView.Items.Add(desc);
            listViewItem.SubItems.AddRange(row);
        }

        private void HistView_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == 0)
                if (HistView.Sorting == (SortOrder)1) HistView.Sorting = (SortOrder)2;
                else HistView.Sorting = (SortOrder)1;
        }

        internal void EraseAllHistory(object sender, EventArgs e)
        {
            Dbtools.SelectQuery("DELETE FROM history");
            MessageBox.Show("Deleted all history items", "Deleted history items", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void listView1_DoubleClick(object sender, EventArgs e) => LoadHistoryElem();
        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter)) LoadHistoryElem();
        }

        private void LoadHistoryElem()
        {
            if (HistView.SelectedItems.Count > 0)
            {
                MainWindow.Navigate_New(HistView.SelectedItems[0].SubItems[1].Text); //, listView1.SelectedItems[0].SubItems[2].Text);
                this.Hide();
            }
        }

        private void EraseHistoryElem(object sender, EventArgs e)
        {
            Clear.Text = "Erasing history...";
            Clear.Enabled = false;
            ListView.SelectedListViewItemCollection selItems = HistView.SelectedItems;
            int count = selItems.Count;
            long[] toErase = new long[selItems.Count];
            string elem = "in (";

            if (selItems.Count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    elem += selItems[i].SubItems[3].Text;
                    if (i < count - 1) elem += ", ";
                }
                elem += ")";
                string[] thingArray = new string[] { elem };
                Dbtools.SelectQuery(HistQueryDelete, thingArray);
                while (selItems.Count > 0)
                {
                    HistView.Items.Remove(selItems[0]);
                }
            }
            MessageBox.Show(count.ToString() + " elements erased", "Deleted history items", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Clear.Enabled = true;
            HistView_SelectedIndexChanged(sender, e);
        }

        private void MainHistory_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                this.Hide();
                e.Cancel = true;
            }
        }

        private void HistView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (HistView.SelectedItems.Count > 0)
            {
                Clear.Text = "Erase selected";
                Clear.Enabled = true;
            }
            else
            {
                Clear.Text = "Delete history...";
                Clear.Enabled = true;
            }
        }

        private void HistView_MouseClick(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right)
            {
                Point ContextLoc = Control.MousePosition;
                if (HistView.SelectedItems.Count == 1)
                {
                    SingleElemContextMenu.Show(ContextLoc);
                }
                else if(HistView.SelectedItems.Count > 1)
                {
                    MoreElemContextMenu.Show(ContextLoc);
                }
            }
        }

        private void NavigateToEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadHistoryElem();
        }

        private void CopyEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (HistView.SelectedItems.Count > 0)
            {
                string url = HistView.SelectedItems[0].SubItems[1].Text; //, listView1.SelectedItems[0].SubItems[2].Text);
                Clipboard.SetText(url);
            }
        }
    }
}
