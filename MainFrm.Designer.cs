namespace WinComp
{
    partial class MainFrm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtClearingFolderPath = new TextBox();
            label1 = new Label();
            clearingFolderBrowserDialog = new FolderBrowserDialog();
            statusStrip1 = new StatusStrip();
            toolStripProgressBar = new ToolStripProgressBar();
            toolStripStatusLabel = new ToolStripStatusLabel();
            btnClearingFolderDialog = new Button();
            btnReferenceFolderDialog = new Button();
            label2 = new Label();
            listFilesToDelete = new ListBox();
            listReferenceFolders = new ListBox();
            label3 = new Label();
            btnDeleteFiles = new Button();
            referenceFoldersBrowserDialog = new FolderBrowserDialog();
            btnScan = new Button();
            btnStopScan = new Button();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtClearingFolderPath
            // 
            txtClearingFolderPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtClearingFolderPath.BackColor = SystemColors.Window;
            txtClearingFolderPath.BorderStyle = BorderStyle.FixedSingle;
            txtClearingFolderPath.Location = new Point(80, 48);
            txtClearingFolderPath.Multiline = true;
            txtClearingFolderPath.Name = "txtClearingFolderPath";
            txtClearingFolderPath.ReadOnly = true;
            txtClearingFolderPath.Size = new Size(1520, 48);
            txtClearingFolderPath.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 16);
            label1.Name = "label1";
            label1.Size = new Size(172, 32);
            label1.TabIndex = 1;
            label1.Text = "Folder to clear:";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(32, 32);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripProgressBar, toolStripStatusLabel });
            statusStrip1.Location = new Point(0, 1005);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1614, 42);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripProgressBar
            // 
            toolStripProgressBar.Name = "toolStripProgressBar";
            toolStripProgressBar.Size = new Size(100, 30);
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(93, 32);
            toolStripStatusLabel.Text = "testtext";
            // 
            // btnClearingFolderDialog
            // 
            btnClearingFolderDialog.Location = new Point(16, 48);
            btnClearingFolderDialog.Name = "btnClearingFolderDialog";
            btnClearingFolderDialog.Size = new Size(48, 48);
            btnClearingFolderDialog.TabIndex = 4;
            btnClearingFolderDialog.UseVisualStyleBackColor = true;
            btnClearingFolderDialog.Click += btnClearingFolderDialog_Click;
            // 
            // btnReferenceFolderDialog
            // 
            btnReferenceFolderDialog.Location = new Point(16, 144);
            btnReferenceFolderDialog.Name = "btnReferenceFolderDialog";
            btnReferenceFolderDialog.Size = new Size(48, 48);
            btnReferenceFolderDialog.TabIndex = 7;
            btnReferenceFolderDialog.UseVisualStyleBackColor = true;
            btnReferenceFolderDialog.Click += btnReferenceFolderDialog_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 112);
            label2.Name = "label2";
            label2.Size = new Size(233, 32);
            label2.TabIndex = 6;
            label2.Text = "Folders to reference:";
            // 
            // listFilesToDelete
            // 
            listFilesToDelete.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listFilesToDelete.FormattingEnabled = true;
            listFilesToDelete.Location = new Point(80, 448);
            listFilesToDelete.Name = "listFilesToDelete";
            listFilesToDelete.Size = new Size(1520, 484);
            listFilesToDelete.TabIndex = 9;
            listFilesToDelete.DoubleClick += listFilesToDelete_DoubleClick;
            // 
            // listReferenceFolders
            // 
            listReferenceFolders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            listReferenceFolders.BorderStyle = BorderStyle.FixedSingle;
            listReferenceFolders.FormattingEnabled = true;
            listReferenceFolders.Location = new Point(80, 144);
            listReferenceFolders.Name = "listReferenceFolders";
            listReferenceFolders.Size = new Size(1520, 130);
            listReferenceFolders.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 413);
            label3.Name = "label3";
            label3.Size = new Size(169, 32);
            label3.TabIndex = 11;
            label3.Text = "Files to delete:";
            // 
            // btnDeleteFiles
            // 
            btnDeleteFiles.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteFiles.Location = new Point(80, 944);
            btnDeleteFiles.Name = "btnDeleteFiles";
            btnDeleteFiles.Size = new Size(224, 48);
            btnDeleteFiles.TabIndex = 12;
            btnDeleteFiles.Text = "Delete";
            btnDeleteFiles.UseVisualStyleBackColor = true;
            btnDeleteFiles.Click += btnDeleteFiles_Click;
            // 
            // referenceFoldersBrowserDialog
            // 
            referenceFoldersBrowserDialog.Multiselect = true;
            // 
            // btnScan
            // 
            btnScan.Enabled = false;
            btnScan.Location = new Point(80, 331);
            btnScan.Name = "btnScan";
            btnScan.Size = new Size(224, 48);
            btnScan.TabIndex = 13;
            btnScan.Text = "Scan";
            btnScan.UseVisualStyleBackColor = true;
            btnScan.Click += btnScan_Click;
            // 
            // btnStopScan
            // 
            btnStopScan.Enabled = false;
            btnStopScan.Location = new Point(310, 331);
            btnStopScan.Name = "btnStopScan";
            btnStopScan.Size = new Size(224, 48);
            btnStopScan.TabIndex = 14;
            btnStopScan.Text = "Stop";
            btnStopScan.UseVisualStyleBackColor = true;
            btnStopScan.Click += btnStopScan_Click;
            // 
            // MainFrm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1614, 1047);
            Controls.Add(btnStopScan);
            Controls.Add(btnScan);
            Controls.Add(btnDeleteFiles);
            Controls.Add(label3);
            Controls.Add(listReferenceFolders);
            Controls.Add(listFilesToDelete);
            Controls.Add(btnReferenceFolderDialog);
            Controls.Add(label2);
            Controls.Add(btnClearingFolderDialog);
            Controls.Add(statusStrip1);
            Controls.Add(label1);
            Controls.Add(txtClearingFolderPath);
            Name = "MainFrm";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtClearingFolderPath;
        private Label label1;
        private FolderBrowserDialog clearingFolderBrowserDialog;
        private StatusStrip statusStrip1;
        private ToolStripProgressBar toolStripProgressBar;
        private Button btnClearingFolderDialog;
        private ToolStripStatusLabel toolStripStatusLabel;
        private Button btnReferenceFolderDialog;
        private Label label2;
        private ListBox listFilesToDelete;
        private ListBox listReferenceFolders;
        private Label label3;
        private Button btnDeleteFiles;
        private FolderBrowserDialog referenceFoldersBrowserDialog;
        private Button btnScan;
        private Button btnStopScan;
    }
}
