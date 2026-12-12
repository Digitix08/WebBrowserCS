
namespace WebBrowserCS
{
    partial class DeveloperOptions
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
            this.ExtV1CheckBox = new System.Windows.Forms.CheckBox();
            this.ExtV2CheckBox = new System.Windows.Forms.CheckBox();
            this.OLHomepageTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BrowserPrefixTextBox = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.ShowBrowser = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ReloadListView = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.ExtV2ListView = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DisplayName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Author = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Version = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.LoadExtV2 = new System.Windows.Forms.Button();
            this.LoadExtV1 = new System.Windows.Forms.Button();
            this.HistEntryTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.AddHist = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.HistEntryNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.EraseAllHist = new System.Windows.Forms.Button();
            this.Apply = new System.Windows.Forms.Button();
            this.Cancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistEntryNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // ExtV1CheckBox
            // 
            this.ExtV1CheckBox.AutoSize = true;
            this.ExtV1CheckBox.Location = new System.Drawing.Point(3, 3);
            this.ExtV1CheckBox.Name = "ExtV1CheckBox";
            this.ExtV1CheckBox.Size = new System.Drawing.Size(90, 17);
            this.ExtV1CheckBox.TabIndex = 0;
            this.ExtV1CheckBox.Text = "Enable ExtV1";
            this.ExtV1CheckBox.UseVisualStyleBackColor = true;
            // 
            // ExtV2CheckBox
            // 
            this.ExtV2CheckBox.AutoSize = true;
            this.ExtV2CheckBox.Location = new System.Drawing.Point(3, 32);
            this.ExtV2CheckBox.Name = "ExtV2CheckBox";
            this.ExtV2CheckBox.Size = new System.Drawing.Size(90, 17);
            this.ExtV2CheckBox.TabIndex = 1;
            this.ExtV2CheckBox.Text = "Enable ExtV2";
            this.ExtV2CheckBox.UseVisualStyleBackColor = true;
            // 
            // OLHomepageTextBox
            // 
            this.OLHomepageTextBox.Location = new System.Drawing.Point(133, 60);
            this.OLHomepageTextBox.Name = "OLHomepageTextBox";
            this.OLHomepageTextBox.Size = new System.Drawing.Size(164, 20);
            this.OLHomepageTextBox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "DefaultOnLineHomepage";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(0, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "BrowserPrefix";
            // 
            // BrowserPrefixTextBox
            // 
            this.BrowserPrefixTextBox.Location = new System.Drawing.Point(133, 86);
            this.BrowserPrefixTextBox.Name = "BrowserPrefixTextBox";
            this.BrowserPrefixTextBox.Size = new System.Drawing.Size(164, 20);
            this.BrowserPrefixTextBox.TabIndex = 4;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.Controls.Add(this.ShowBrowser, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.Apply, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.Cancel, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // ShowBrowser
            // 
            this.ShowBrowser.Location = new System.Drawing.Point(3, 423);
            this.ShowBrowser.Name = "ShowBrowser";
            this.ShowBrowser.Size = new System.Drawing.Size(139, 23);
            this.ShowBrowser.TabIndex = 16;
            this.ShowBrowser.Text = "Show managed Browser";
            this.ShowBrowser.UseVisualStyleBackColor = true;
            this.ShowBrowser.Click += new System.EventHandler(this.ShowBrowser_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.tableLayoutPanel1.SetColumnSpan(this.panel1, 9);
            this.panel1.Controls.Add(this.ReloadListView);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.ExtV2ListView);
            this.panel1.Controls.Add(this.LoadExtV2);
            this.panel1.Controls.Add(this.LoadExtV1);
            this.panel1.Controls.Add(this.HistEntryTextBox);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.AddHist);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.HistEntryNumericUpDown);
            this.panel1.Controls.Add(this.EraseAllHist);
            this.panel1.Controls.Add(this.ExtV1CheckBox);
            this.panel1.Controls.Add(this.ExtV2CheckBox);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.OLHomepageTextBox);
            this.panel1.Controls.Add(this.BrowserPrefixTextBox);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(794, 414);
            this.panel1.TabIndex = 7;
            // 
            // ReloadListView
            // 
            this.ReloadListView.Location = new System.Drawing.Point(531, 5);
            this.ReloadListView.Name = "ReloadListView";
            this.ReloadListView.Size = new System.Drawing.Size(75, 23);
            this.ReloadListView.TabIndex = 16;
            this.ReloadListView.Text = "Reload";
            this.ReloadListView.UseVisualStyleBackColor = true;
            this.ReloadListView.Click += new System.EventHandler(this.ReloadListView_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(451, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "Loaded ExtV2";
            // 
            // ExtV2ListView
            // 
            this.ExtV2ListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.DisplayName,
            this.Author,
            this.Version});
            this.ExtV2ListView.HideSelection = false;
            this.ExtV2ListView.Location = new System.Drawing.Point(454, 32);
            this.ExtV2ListView.Name = "ExtV2ListView";
            this.ExtV2ListView.Size = new System.Drawing.Size(294, 350);
            this.ExtV2ListView.TabIndex = 14;
            this.ExtV2ListView.UseCompatibleStateImageBehavior = false;
            this.ExtV2ListView.View = System.Windows.Forms.View.Details;
            // 
            // ID
            // 
            this.ID.Text = "ID";
            this.ID.Width = 133;
            // 
            // DisplayName
            // 
            this.DisplayName.Text = "DisplayName";
            this.DisplayName.Width = 121;
            // 
            // Author
            // 
            this.Author.Text = "Author";
            this.Author.Width = 87;
            // 
            // Version
            // 
            this.Version.Text = "Version";
            // 
            // LoadExtV2
            // 
            this.LoadExtV2.Location = new System.Drawing.Point(107, 28);
            this.LoadExtV2.Name = "LoadExtV2";
            this.LoadExtV2.Size = new System.Drawing.Size(139, 23);
            this.LoadExtV2.TabIndex = 13;
            this.LoadExtV2.Text = "Load Extensions (new)";
            this.LoadExtV2.UseVisualStyleBackColor = true;
            this.LoadExtV2.Click += new System.EventHandler(this.LoadExtV2_Click);
            // 
            // LoadExtV1
            // 
            this.LoadExtV1.Location = new System.Drawing.Point(107, -1);
            this.LoadExtV1.Name = "LoadExtV1";
            this.LoadExtV1.Size = new System.Drawing.Size(139, 23);
            this.LoadExtV1.TabIndex = 12;
            this.LoadExtV1.Text = "Load Extensions (old)";
            this.LoadExtV1.UseVisualStyleBackColor = true;
            this.LoadExtV1.Click += new System.EventHandler(this.LoadExtV1_Click);
            // 
            // HistEntryTextBox
            // 
            this.HistEntryTextBox.Location = new System.Drawing.Point(6, 179);
            this.HistEntryTextBox.Name = "HistEntryTextBox";
            this.HistEntryTextBox.Size = new System.Drawing.Size(164, 20);
            this.HistEntryTextBox.TabIndex = 11;
            this.HistEntryTextBox.Text = "http://test.com";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(161, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "History entries of";
            // 
            // AddHist
            // 
            this.AddHist.Location = new System.Drawing.Point(176, 177);
            this.AddHist.Name = "AddHist";
            this.AddHist.Size = new System.Drawing.Size(136, 23);
            this.AddHist.TabIndex = 9;
            this.AddHist.Text = "Add History Entries";
            this.AddHist.UseVisualStyleBackColor = true;
            this.AddHist.Click += new System.EventHandler(this.AddHist_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Add";
            // 
            // HistEntryNumericUpDown
            // 
            this.HistEntryNumericUpDown.Location = new System.Drawing.Point(35, 153);
            this.HistEntryNumericUpDown.Name = "HistEntryNumericUpDown";
            this.HistEntryNumericUpDown.Size = new System.Drawing.Size(120, 20);
            this.HistEntryNumericUpDown.TabIndex = 7;
            // 
            // EraseAllHist
            // 
            this.EraseAllHist.Location = new System.Drawing.Point(3, 118);
            this.EraseAllHist.Name = "EraseAllHist";
            this.EraseAllHist.Size = new System.Drawing.Size(142, 23);
            this.EraseAllHist.TabIndex = 6;
            this.EraseAllHist.Text = "Erase All History";
            this.EraseAllHist.UseVisualStyleBackColor = true;
            this.EraseAllHist.Click += new System.EventHandler(this.EraseAllHist_Click);
            // 
            // Apply
            // 
            this.Apply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Apply.Location = new System.Drawing.Point(723, 423);
            this.Apply.Name = "Apply";
            this.Apply.Size = new System.Drawing.Size(74, 24);
            this.Apply.TabIndex = 8;
            this.Apply.Text = "Apply";
            this.Apply.UseVisualStyleBackColor = true;
            this.Apply.Click += new System.EventHandler(this.Apply_Click);
            // 
            // Cancel
            // 
            this.Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Cancel.Location = new System.Drawing.Point(643, 423);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(74, 24);
            this.Cancel.TabIndex = 9;
            this.Cancel.Text = "Cancel";
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // DeveloperOptions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "DeveloperOptions";
            this.Text = "DeveloperOptions";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DeveloperOptions_FormClosing);
            this.Load += new System.EventHandler(this.DeveloperOptions_Load);
            this.VisibleChanged += new System.EventHandler(this.DeveloperOptions_VisibleChanged);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistEntryNumericUpDown)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.CheckBox ExtV1CheckBox;
        private System.Windows.Forms.CheckBox ExtV2CheckBox;
        private System.Windows.Forms.TextBox OLHomepageTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox BrowserPrefixTextBox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button LoadExtV2;
        private System.Windows.Forms.Button LoadExtV1;
        private System.Windows.Forms.TextBox HistEntryTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button AddHist;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown HistEntryNumericUpDown;
        private System.Windows.Forms.Button EraseAllHist;
        private System.Windows.Forms.Button Apply;
        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListView ExtV2ListView;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader DisplayName;
        private System.Windows.Forms.ColumnHeader Author;
        private System.Windows.Forms.ColumnHeader Version;
        private System.Windows.Forms.Button ShowBrowser;
        private System.Windows.Forms.Button ReloadListView;
    }
}