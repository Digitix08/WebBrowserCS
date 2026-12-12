using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebBrowserCS.CtrlObj
{
    public partial class FullScreenForm : Form
    {
        public delegate void OnURLChanged(string url, Control caller);
        public event OnURLChanged URLChanged;
        public delegate void OnReloadFrame(Control caller);
        public event OnReloadFrame ReloadFrame;
        CancellationTokenSource toastDelay;
        CancellationTokenSource urlBarDelay;
        CancellationTokenSource progressBarDelay;
        public FullScreenForm()
        {
            InitializeComponent();
            foreach(Control ctrl in this.Controls)
            {
                ctrl.Visible = false;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            if (keyData == Keys.F11)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async void ShowFullscreenToast()
        {
            toastDelay?.Cancel();
            toastDelay = new CancellationTokenSource();
            toast.Location = new Point(
                (this.ClientSize.Width - toast.PreferredWidth) / 2,
                20
            );
            toast.Visible = true;
            toast.BringToFront();
            try
            {
                await Task.Delay(2000, toastDelay.Token);

                toast.SendToBack();
                toast.Visible = false;
            }
            catch (TaskCanceledException) { }
        }

        public async void ShowFullscreenNavBar(string url = null, int duration = 1000)
        {
            urlBarDelay?.Cancel();
            urlBarDelay = new CancellationTokenSource();
            urlBar.Location = new Point(0, 0);
            urlBar.Width = ClientRectangle.Width;
            urlBar.BringToFront();
            if (!GoToUrl.Focused && url != null)
            {
                GoToUrl.Text = url;
            }
            urlBar.Visible = true;
            try
            {
                await Task.Delay(duration, urlBarDelay.Token);
                if (duration == 0 || (!urlBar.ClientRectangle.Contains(urlBar.PointToClient(Cursor.Position)) && !GoToUrl.Focused))
                {
                    urlBar.SendToBack();
                    urlBar.Visible = false;
                }
                else ShowFullscreenNavBar(url);
            }
            catch (TaskCanceledException) { }
        }

        public async void ShowFullscreenProgressBar(int percent)
        {
            progressBarDelay?.Cancel();
            progressBarDelay = new CancellationTokenSource();
            progressBar.Location = new Point(0, ClientRectangle.Height - progressBar.PreferredSize.Height);
            progressBar.Width = ClientRectangle.Width;
            progressBar.BringToFront();
            progressBar.Value = percent;
            progressBar.Visible = true;
            try
            {
                await Task.Delay(1000, progressBarDelay.Token);

                progressBar.SendToBack();
                progressBar.Visible = false;
            }
            catch (TaskCanceledException) { }
        }

        private void FullScreenForm_Load(object sender, EventArgs e)
        {
            TopPanel.Visible = true;
            ShowFullscreenToast();
        }

        private void Reload_Click(object sender, EventArgs e) => ReloadFrame?.Invoke(this);
        private void GoTo_Click(object sender, EventArgs e) => URLChanged?.Invoke(GoToUrl.Text, this);

        private void GoToUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                URLChanged?.Invoke(GoToUrl.Text, this);
                if (GoToUrl.Focused)
                {
                    this.ActiveControl = null;
                }
            }
        }

        private void TopPanel_MouseEnter(object sender, EventArgs e)
        {
            ShowFullscreenNavBar();
        }
    }
}
