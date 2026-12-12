
namespace WebBrowserCS.IEMode
{
    partial class SCRErrorIE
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SCRErrorIE));
            this.LogLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.Clear = new System.Windows.Forms.Button();
            this.LogList = new System.Windows.Forms.ListView();
            this.Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Desc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TimeDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.LogLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // LogLayoutPanel
            // 
            this.LogLayoutPanel.ColumnCount = 2;
            this.LogLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.LogLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LogLayoutPanel.Controls.Add(this.Clear, 0, 2);
            this.LogLayoutPanel.Controls.Add(this.LogList, 0, 1);
            this.LogLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.LogLayoutPanel.Name = "LogLayoutPanel";
            this.LogLayoutPanel.RowCount = 3;
            this.LogLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.LogLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LogLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.LogLayoutPanel.Size = new System.Drawing.Size(550, 350);
            this.LogLayoutPanel.TabIndex = 3;
            // 
            // Clear
            // 
            this.Clear.Location = new System.Drawing.Point(3, 323);
            this.Clear.Name = "Clear";
            this.Clear.Size = new System.Drawing.Size(75, 23);
            this.Clear.TabIndex = 2;
            this.Clear.Text = "Clear";
            this.Clear.UseVisualStyleBackColor = true;
            this.Clear.Click += new System.EventHandler(this.Clear_Click);
            // 
            // LogList
            // 
            this.LogList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.TimeDate,
            this.Type,
            this.Desc});
            this.LogLayoutPanel.SetColumnSpan(this.LogList, 2);
            this.LogList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogList.FullRowSelect = true;
            this.LogList.HideSelection = false;
            this.LogList.Location = new System.Drawing.Point(3, 23);
            this.LogList.Name = "LogList";
            this.LogList.Size = new System.Drawing.Size(544, 294);
            this.LogList.TabIndex = 3;
            this.LogList.UseCompatibleStateImageBehavior = false;
            this.LogList.View = System.Windows.Forms.View.Details;
            this.LogList.Click += new System.EventHandler(this.LogList_Click);
            this.LogList.DoubleClick += new System.EventHandler(this.LogList_DoubleClick);
            this.LogList.KeyUp += new System.Windows.Forms.KeyEventHandler(this.LogList_KeyUp);
            // 
            // Type
            // 
            this.Type.Text = "Type";
            this.Type.Width = 95;
            // 
            // Desc
            // 
            this.Desc.Text = "Description";
            this.Desc.Width = 445;
            // 
            // TimeDate
            // 
            this.TimeDate.Text = "Date / Time";
            this.TimeDate.Width = 80;
            // 
            // SCRErrorIE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 350);
            this.Controls.Add(this.LogLayoutPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "SCRErrorIE";
            this.Text = "Script Errors";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SCRErrorIE_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SCRErrorIE_KeyDown);
            this.LogLayoutPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel LogLayoutPanel;
        private System.Windows.Forms.Button Clear;
        private System.Windows.Forms.ListView LogList;
        private System.Windows.Forms.ColumnHeader Type;
        private System.Windows.Forms.ColumnHeader Desc;
        private System.Windows.Forms.ColumnHeader TimeDate;
    }
}