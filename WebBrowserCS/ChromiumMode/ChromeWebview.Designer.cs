
namespace WebBrowserCS
{
    partial class ChromeWebview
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.GoTo = new System.Windows.Forms.PictureBox();
            this.Search = new System.Windows.Forms.PictureBox();
            this.SearchContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SearchTitle = new System.Windows.Forms.ToolStripMenuItem();
            this.Search1 = new System.Windows.Forms.ToolStripMenuItem();
            this.Search2 = new System.Windows.Forms.ToolStripMenuItem();
            this.Search3 = new System.Windows.Forms.ToolStripMenuItem();
            this.Search4 = new System.Windows.Forms.ToolStripMenuItem();
            this.Search5 = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.CurrentUrl = new System.Windows.Forms.ToolStripStatusLabel();
            this.status = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.DebStart = new System.Windows.Forms.ToolStripStatusLabel();
            this.DebMode = new System.Windows.Forms.ToolStripDropDownButton();
            this.dockedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.standaloneWindowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripSpacer = new System.Windows.Forms.ToolStripStatusLabel();
            this.Forward = new System.Windows.Forms.PictureBox();
            this.Reload = new System.Windows.Forms.PictureBox();
            this.GoHome = new System.Windows.Forms.PictureBox();
            this.Back = new System.Windows.Forms.PictureBox();
            this.GoToUrl = new System.Windows.Forms.TextBox();
            this.PleaseWaitLabel = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GoTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Search)).BeginInit();
            this.SearchContextMenuStrip.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Forward)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Reload)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GoHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Back)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 7;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Controls.Add(this.GoTo, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.Search, 6, 0);
            this.tableLayoutPanel1.Controls.Add(this.statusStrip1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.Forward, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.Reload, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.GoHome, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.Back, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.GoToUrl, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.PleaseWaitLabel, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(533, 306);
            this.tableLayoutPanel1.TabIndex = 1;
            this.tableLayoutPanel1.Resize += new System.EventHandler(this.tableLayoutPanel1_Resize);
            // 
            // GoTo
            // 
            this.GoTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GoTo.Image = global::WebBrowserCS.Properties.Resources.go;
            this.GoTo.Location = new System.Drawing.Point(475, 2);
            this.GoTo.Margin = new System.Windows.Forms.Padding(2);
            this.GoTo.Name = "GoTo";
            this.GoTo.Size = new System.Drawing.Size(26, 28);
            this.GoTo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.GoTo.TabIndex = 16;
            this.GoTo.TabStop = false;
            this.GoTo.Click += new System.EventHandler(this.GoTo_Click);
            this.GoTo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            this.GoTo.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            // 
            // Search
            // 
            this.Search.ContextMenuStrip = this.SearchContextMenuStrip;
            this.Search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Search.Image = global::WebBrowserCS.Properties.Resources.search;
            this.Search.Location = new System.Drawing.Point(505, 2);
            this.Search.Margin = new System.Windows.Forms.Padding(2);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(26, 28);
            this.Search.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Search.TabIndex = 33;
            this.Search.TabStop = false;
            this.Search.Click += new System.EventHandler(this.Search_Click);
            this.Search.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            this.Search.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            // 
            // SearchContextMenuStrip
            // 
            this.SearchContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.SearchContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SearchTitle,
            this.Search1,
            this.Search2,
            this.Search3,
            this.Search4,
            this.Search5});
            this.SearchContextMenuStrip.Name = "MoreContextMenuStrip";
            this.SearchContextMenuStrip.Size = new System.Drawing.Size(145, 136);
            // 
            // SearchTitle
            // 
            this.SearchTitle.Enabled = false;
            this.SearchTitle.Name = "SearchTitle";
            this.SearchTitle.Size = new System.Drawing.Size(144, 22);
            this.SearchTitle.Text = "Search with...";
            // 
            // Search1
            // 
            this.Search1.Name = "Search1";
            this.Search1.Size = new System.Drawing.Size(144, 22);
            this.Search1.Text = "Search1";
            this.Search1.Click += new System.EventHandler(this.DoSearch_Click);
            // 
            // Search2
            // 
            this.Search2.Name = "Search2";
            this.Search2.Size = new System.Drawing.Size(144, 22);
            this.Search2.Text = "Search2";
            this.Search2.Click += new System.EventHandler(this.DoSearch_Click);
            // 
            // Search3
            // 
            this.Search3.Name = "Search3";
            this.Search3.Size = new System.Drawing.Size(144, 22);
            this.Search3.Text = "Search3";
            this.Search3.Click += new System.EventHandler(this.DoSearch_Click);
            // 
            // Search4
            // 
            this.Search4.Name = "Search4";
            this.Search4.Size = new System.Drawing.Size(144, 22);
            this.Search4.Text = "Search4";
            this.Search4.Click += new System.EventHandler(this.DoSearch_Click);
            // 
            // Search5
            // 
            this.Search5.Name = "Search5";
            this.Search5.Size = new System.Drawing.Size(144, 22);
            this.Search5.Text = "Search5";
            this.Search5.Click += new System.EventHandler(this.DoSearch_Click);
            // 
            // statusStrip1
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.statusStrip1, 10);
            this.statusStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripProgressBar1,
            this.CurrentUrl,
            this.status,
            this.toolStripStatusLabel2,
            this.DebStart,
            this.DebMode,
            this.ToolStripSpacer});
            this.statusStrip1.Location = new System.Drawing.Point(0, 286);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 10, 0);
            this.statusStrip1.Size = new System.Drawing.Size(533, 20);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripProgressBar1
            // 
            this.toolStripProgressBar1.MarqueeAnimationSpeed = 50;
            this.toolStripProgressBar1.Name = "toolStripProgressBar1";
            this.toolStripProgressBar1.Size = new System.Drawing.Size(150, 14);
            this.toolStripProgressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            // 
            // CurrentUrl
            // 
            this.CurrentUrl.Name = "CurrentUrl";
            this.CurrentUrl.Size = new System.Drawing.Size(171, 15);
            this.CurrentUrl.Spring = true;
            this.CurrentUrl.Text = "CurrentUrl";
            this.CurrentUrl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // status
            // 
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(35, 15);
            this.status.Text = "Done";
            this.status.Click += new System.EventHandler(this.CurrentUrl_Click);
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(65, 15);
            this.toolStripStatusLabel2.Text = "Chromium";
            // 
            // DebStart
            // 
            this.DebStart.Name = "DebStart";
            this.DebStart.Size = new System.Drawing.Size(76, 15);
            this.DebStart.Text = "Debug mode";
            this.DebStart.Click += new System.EventHandler(this.DebMode_Click);
            // 
            // DebMode
            // 
            this.DebMode.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dockedToolStripMenuItem,
            this.standaloneWindowToolStripMenuItem});
            this.DebMode.Name = "DebMode";
            this.DebMode.Size = new System.Drawing.Size(13, 18);
            // 
            // dockedToolStripMenuItem
            // 
            this.dockedToolStripMenuItem.Checked = true;
            this.dockedToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.dockedToolStripMenuItem.Name = "dockedToolStripMenuItem";
            this.dockedToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.dockedToolStripMenuItem.Text = "Docked";
            this.dockedToolStripMenuItem.Click += new System.EventHandler(this.DevToolsToolStripMenuItem_Click);
            // 
            // standaloneWindowToolStripMenuItem
            // 
            this.standaloneWindowToolStripMenuItem.Name = "standaloneWindowToolStripMenuItem";
            this.standaloneWindowToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.standaloneWindowToolStripMenuItem.Text = "Standalone window";
            this.standaloneWindowToolStripMenuItem.Click += new System.EventHandler(this.DevToolsToolStripMenuItem_Click);
            // 
            // ToolStripSpacer
            // 
            this.ToolStripSpacer.Name = "ToolStripSpacer";
            this.ToolStripSpacer.Size = new System.Drawing.Size(10, 15);
            this.ToolStripSpacer.Text = " ";
            // 
            // Forward
            // 
            this.Forward.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Forward.Image = global::WebBrowserCS.Properties.Resources.arrow_forward;
            this.Forward.Location = new System.Drawing.Point(92, 2);
            this.Forward.Margin = new System.Windows.Forms.Padding(2);
            this.Forward.Name = "Forward";
            this.Forward.Size = new System.Drawing.Size(26, 28);
            this.Forward.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Forward.TabIndex = 15;
            this.Forward.TabStop = false;
            this.Forward.Click += new System.EventHandler(this.Forward_Click);
            this.Forward.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            this.Forward.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            // 
            // Reload
            // 
            this.Reload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Reload.Image = global::WebBrowserCS.Properties.Resources.arrow_reload;
            this.Reload.Location = new System.Drawing.Point(62, 2);
            this.Reload.Margin = new System.Windows.Forms.Padding(2);
            this.Reload.Name = "Reload";
            this.Reload.Size = new System.Drawing.Size(26, 28);
            this.Reload.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Reload.TabIndex = 13;
            this.Reload.TabStop = false;
            this.Reload.Click += new System.EventHandler(this.Reload_Click);
            this.Reload.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            this.Reload.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            // 
            // GoHome
            // 
            this.GoHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GoHome.Image = global::WebBrowserCS.Properties.Resources.home;
            this.GoHome.Location = new System.Drawing.Point(32, 2);
            this.GoHome.Margin = new System.Windows.Forms.Padding(2);
            this.GoHome.Name = "GoHome";
            this.GoHome.Size = new System.Drawing.Size(26, 28);
            this.GoHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.GoHome.TabIndex = 14;
            this.GoHome.TabStop = false;
            this.GoHome.Click += new System.EventHandler(this.GoHome_Click);
            this.GoHome.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            this.GoHome.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            // 
            // Back
            // 
            this.Back.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Back.Image = global::WebBrowserCS.Properties.Resources.arrow_back;
            this.Back.Location = new System.Drawing.Point(2, 2);
            this.Back.Margin = new System.Windows.Forms.Padding(2);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(26, 28);
            this.Back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Back.TabIndex = 18;
            this.Back.TabStop = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            this.Back.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            this.Back.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Picture_invert);
            // 
            // GoToUrl
            // 
            this.GoToUrl.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.GoToUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GoToUrl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GoToUrl.Location = new System.Drawing.Point(122, 2);
            this.GoToUrl.Margin = new System.Windows.Forms.Padding(2);
            this.GoToUrl.MaximumSize = new System.Drawing.Size(24577, 100);
            this.GoToUrl.Name = "GoToUrl";
            this.GoToUrl.Size = new System.Drawing.Size(349, 29);
            this.GoToUrl.TabIndex = 17;
            this.GoToUrl.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GoToUrl_KeyDown);
            // 
            // PleaseWaitLabel
            // 
            this.PleaseWaitLabel.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.PleaseWaitLabel, 10);
            this.PleaseWaitLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PleaseWaitLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PleaseWaitLabel.Location = new System.Drawing.Point(2, 32);
            this.PleaseWaitLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.PleaseWaitLabel.Name = "PleaseWaitLabel";
            this.PleaseWaitLabel.Size = new System.Drawing.Size(529, 254);
            this.PleaseWaitLabel.TabIndex = 34;
            this.PleaseWaitLabel.Text = "CEFSharp is starting...\r\nPlease wait...";
            this.PleaseWaitLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ChromeWebview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ChromeWebview";
            this.Size = new System.Drawing.Size(533, 306);
            this.Load += new System.EventHandler(this.Chromewebview_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GoTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Search)).EndInit();
            this.SearchContextMenuStrip.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Forward)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Reload)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GoHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Back)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.PictureBox Back;
        private System.Windows.Forms.PictureBox GoHome;
        private System.Windows.Forms.PictureBox Reload;
        private System.Windows.Forms.PictureBox Forward;
        private System.Windows.Forms.TextBox GoToUrl;
        private System.Windows.Forms.PictureBox GoTo;
        private System.Windows.Forms.PictureBox Search;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar1;
        private System.Windows.Forms.ToolStripStatusLabel status;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel DebStart;
        private System.Windows.Forms.ToolStripDropDownButton DebMode;
        private System.Windows.Forms.ToolStripMenuItem dockedToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem standaloneWindowToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel CurrentUrl;
        private System.Windows.Forms.ContextMenuStrip SearchContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem SearchTitle;
        private System.Windows.Forms.ToolStripMenuItem Search1;
        private System.Windows.Forms.ToolStripMenuItem Search2;
        private System.Windows.Forms.ToolStripMenuItem Search3;
        private System.Windows.Forms.ToolStripMenuItem Search4;
        private System.Windows.Forms.ToolStripMenuItem Search5;
        private System.Windows.Forms.Label PleaseWaitLabel;
        private System.Windows.Forms.ToolStripStatusLabel ToolStripSpacer;
    }
}
