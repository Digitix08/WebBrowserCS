
namespace WebBrowserCS.CtrlObj
{
    partial class FullScreenForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.toast = new System.Windows.Forms.Label();
            this.urlBar = new System.Windows.Forms.TableLayoutPanel();
            this.GoToUrl = new System.Windows.Forms.TextBox();
            this.GoTo = new System.Windows.Forms.PictureBox();
            this.Reload = new System.Windows.Forms.PictureBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.TopPanel = new System.Windows.Forms.Panel();
            this.urlBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GoTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Reload)).BeginInit();
            this.SuspendLayout();
            // 
            // toast
            // 
            this.toast.AutoSize = true;
            this.toast.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.toast.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toast.ForeColor = System.Drawing.Color.White;
            this.toast.Location = new System.Drawing.Point(0, 50);
            this.toast.Name = "toast";
            this.toast.Padding = new System.Windows.Forms.Padding(30, 12, 30, 12);
            this.toast.Size = new System.Drawing.Size(231, 43);
            this.toast.TabIndex = 0;
            this.toast.Text = "Press ESC to exit fullscreen";
            // 
            // urlBar
            // 
            this.urlBar.ColumnCount = 3;
            this.urlBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.urlBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.urlBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.urlBar.Controls.Add(this.GoToUrl, 1, 0);
            this.urlBar.Controls.Add(this.GoTo, 2, 0);
            this.urlBar.Controls.Add(this.Reload, 0, 0);
            this.urlBar.Location = new System.Drawing.Point(0, 0);
            this.urlBar.Name = "urlBar";
            this.urlBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.urlBar.RowCount = 1;
            this.urlBar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.urlBar.Size = new System.Drawing.Size(642, 32);
            this.urlBar.TabIndex = 1;
            // 
            // GoToUrl
            // 
            this.GoToUrl.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.GoToUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GoToUrl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GoToUrl.Location = new System.Drawing.Point(30, 0);
            this.GoToUrl.Margin = new System.Windows.Forms.Padding(0);
            this.GoToUrl.MaximumSize = new System.Drawing.Size(24577, 100);
            this.GoToUrl.Name = "GoToUrl";
            this.GoToUrl.Size = new System.Drawing.Size(582, 29);
            this.GoToUrl.TabIndex = 27;
            this.GoToUrl.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GoToUrl_KeyDown);
            // 
            // GoTo
            // 
            this.GoTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GoTo.Image = global::WebBrowserCS.Properties.Resources.go;
            this.GoTo.Location = new System.Drawing.Point(614, 2);
            this.GoTo.Margin = new System.Windows.Forms.Padding(2);
            this.GoTo.Name = "GoTo";
            this.GoTo.Size = new System.Drawing.Size(26, 26);
            this.GoTo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.GoTo.TabIndex = 26;
            this.GoTo.TabStop = false;
            this.GoTo.Click += new System.EventHandler(this.GoTo_Click);
            // 
            // Reload
            // 
            this.Reload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Reload.Image = global::WebBrowserCS.Properties.Resources.arrow_reload;
            this.Reload.Location = new System.Drawing.Point(2, 2);
            this.Reload.Margin = new System.Windows.Forms.Padding(2);
            this.Reload.Name = "Reload";
            this.Reload.Size = new System.Drawing.Size(26, 26);
            this.Reload.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Reload.TabIndex = 25;
            this.Reload.TabStop = false;
            this.Reload.Click += new System.EventHandler(this.Reload_Click);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(0, 93);
            this.progressBar.Margin = new System.Windows.Forms.Padding(0);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(100, 10);
            this.progressBar.TabIndex = 2;
            this.progressBar.Value = 50;
            // 
            // TopPanel
            // 
            this.TopPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TopPanel.Location = new System.Drawing.Point(0, 0);
            this.TopPanel.Name = "TopPanel";
            this.TopPanel.Size = new System.Drawing.Size(800, 1);
            this.TopPanel.TabIndex = 3;
            this.TopPanel.MouseEnter += new System.EventHandler(this.TopPanel_MouseEnter);
            // 
            // FullScreenForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TopPanel);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.urlBar);
            this.Controls.Add(this.toast);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FullScreenForm";
            this.Text = "WebBrowserCS";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FullScreenForm_Load);
            this.urlBar.ResumeLayout(false);
            this.urlBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GoTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Reload)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label toast;
        private System.Windows.Forms.TableLayoutPanel urlBar;
        private System.Windows.Forms.TextBox GoToUrl;
        private System.Windows.Forms.PictureBox GoTo;
        private System.Windows.Forms.PictureBox Reload;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Panel TopPanel;
    }
}