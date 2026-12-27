
namespace WebBrowserCS.IEMode
{
    partial class SCRErrorIEControl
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
            this.ScrErrorPanel = new System.Windows.Forms.TableLayoutPanel();
            this.Clear = new System.Windows.Forms.Button();
            this.LogList = new System.Windows.Forms.ListView();
            this.Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Desc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.disableErrorLog = new System.Windows.Forms.CheckBox();
            this.disableJS = new System.Windows.Forms.CheckBox();
            this.TimeDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ScrErrorPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // ScrErrorPanel
            // 
            this.ScrErrorPanel.ColumnCount = 3;
            this.ScrErrorPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.ScrErrorPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.ScrErrorPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ScrErrorPanel.Controls.Add(this.Clear, 0, 1);
            this.ScrErrorPanel.Controls.Add(this.LogList, 0, 0);
            this.ScrErrorPanel.Controls.Add(this.disableErrorLog, 2, 1);
            this.ScrErrorPanel.Controls.Add(this.disableJS, 1, 1);
            this.ScrErrorPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ScrErrorPanel.Location = new System.Drawing.Point(0, 0);
            this.ScrErrorPanel.Name = "ScrErrorPanel";
            this.ScrErrorPanel.RowCount = 2;
            this.ScrErrorPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ScrErrorPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.ScrErrorPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.ScrErrorPanel.Size = new System.Drawing.Size(579, 272);
            this.ScrErrorPanel.TabIndex = 2;
            // 
            // Clear
            // 
            this.Clear.Location = new System.Drawing.Point(3, 245);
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
            this.ScrErrorPanel.SetColumnSpan(this.LogList, 3);
            this.LogList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogList.FullRowSelect = true;
            this.LogList.HideSelection = false;
            this.LogList.Location = new System.Drawing.Point(3, 3);
            this.LogList.Name = "LogList";
            this.LogList.Size = new System.Drawing.Size(573, 236);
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
            this.Type.Width = 59;
            // 
            // Desc
            // 
            this.Desc.Text = "Description";
            this.Desc.Width = 445;
            // 
            // disableErrorLog
            // 
            this.disableErrorLog.AutoSize = true;
            this.disableErrorLog.Location = new System.Drawing.Point(253, 245);
            this.disableErrorLog.Name = "disableErrorLog";
            this.disableErrorLog.Size = new System.Drawing.Size(156, 17);
            this.disableErrorLog.TabIndex = 5;
            this.disableErrorLog.Text = "Disable console.log redirect";
            this.disableErrorLog.UseVisualStyleBackColor = true;
            this.disableErrorLog.CheckedChanged += new System.EventHandler(this.disableErrorLog_CheckedChanged);
            this.disableErrorLog.Click += new System.EventHandler(this.disableErrorLog_Click);
            // 
            // disableJS
            // 
            this.disableJS.AutoSize = true;
            this.disableJS.Location = new System.Drawing.Point(103, 245);
            this.disableJS.Name = "disableJS";
            this.disableJS.Size = new System.Drawing.Size(106, 17);
            this.disableJS.TabIndex = 4;
            this.disableJS.Text = "Disable JS Errors";
            this.disableJS.UseVisualStyleBackColor = true;
            this.disableJS.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // TimeDate
            // 
            this.TimeDate.Text = "Date / Time";
            this.TimeDate.Width = 75;
            // 
            // SCRErrorIEControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ScrErrorPanel);
            this.Name = "SCRErrorIEControl";
            this.Size = new System.Drawing.Size(579, 272);
            this.ScrErrorPanel.ResumeLayout(false);
            this.ScrErrorPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel ScrErrorPanel;
        private System.Windows.Forms.Button Clear;
        private System.Windows.Forms.ListView LogList;
        private System.Windows.Forms.ColumnHeader Type;
        private System.Windows.Forms.ColumnHeader Desc;
        private System.Windows.Forms.CheckBox disableJS;
        private System.Windows.Forms.CheckBox disableErrorLog;
        private System.Windows.Forms.ColumnHeader TimeDate;
    }
}
