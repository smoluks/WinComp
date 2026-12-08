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
            components = new System.ComponentModel.Container();
            mainLayout = new TableLayoutPanel();
            grpClearing = new GroupBox();
            clearingLayout = new TableLayoutPanel();
            lblClearingHint = new Label();
            txtClearingFolderPath = new TextBox();
            btnClearingFolderDialog = new Button();
            grpReference = new GroupBox();
            referenceLayout = new TableLayoutPanel();
            lblReferenceHint = new Label();
            listReferenceFolders = new ListBox();
            referenceButtons = new FlowLayoutPanel();
            btnReferenceFolderDialog = new Button();
            btnRemoveReferenceFolder = new Button();
            btnClearReferenceFolders = new Button();
            scanPanel = new FlowLayoutPanel();
            btnScan = new Button();
            btnStopScan = new Button();
            grpResults = new GroupBox();
            resultsLayout = new TableLayoutPanel();
            lblResultsHint = new Label();
            listFilesToDelete = new ListView();
            colFile = new ColumnHeader();
            colSize = new ColumnHeader();
            colReason = new ColumnHeader();
            resultButtons = new FlowLayoutPanel();
            btnCheckAll = new Button();
            btnUncheckAll = new Button();
            btnShowInExplorer = new Button();
            deletePanel = new FlowLayoutPanel();
            btnDeleteFiles = new Button();
            chkRecycleBin = new CheckBox();
            lblSummary = new Label();
            statusStrip1 = new StatusStrip();
            toolStripProgressBar = new ToolStripProgressBar();
            toolStripStatusLabel = new ToolStripStatusLabel();
            clearingFolderBrowserDialog = new FolderBrowserDialog();
            referenceFoldersBrowserDialog = new FolderBrowserDialog();
            toolTip = new ToolTip(components);
            mainLayout.SuspendLayout();
            grpClearing.SuspendLayout();
            clearingLayout.SuspendLayout();
            grpReference.SuspendLayout();
            referenceLayout.SuspendLayout();
            referenceButtons.SuspendLayout();
            scanPanel.SuspendLayout();
            grpResults.SuspendLayout();
            resultsLayout.SuspendLayout();
            resultButtons.SuspendLayout();
            deletePanel.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // mainLayout
            //
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(grpClearing, 0, 0);
            mainLayout.Controls.Add(grpReference, 0, 1);
            mainLayout.Controls.Add(scanPanel, 0, 2);
            mainLayout.Controls.Add(grpResults, 0, 3);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(12);
            mainLayout.RowCount = 4;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 270F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.Size = new Size(1614, 1005);
            mainLayout.TabIndex = 0;
            //
            // grpClearing
            //
            grpClearing.AutoSize = true;
            grpClearing.Controls.Add(clearingLayout);
            grpClearing.Dock = DockStyle.Fill;
            grpClearing.Name = "grpClearing";
            grpClearing.Padding = new Padding(12, 6, 12, 12);
            grpClearing.TabIndex = 0;
            grpClearing.TabStop = false;
            grpClearing.Text = "Step 1. Folder to clean";
            //
            // clearingLayout
            //
            clearingLayout.AutoSize = true;
            clearingLayout.ColumnCount = 2;
            clearingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            clearingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            clearingLayout.Controls.Add(lblClearingHint, 0, 0);
            clearingLayout.Controls.Add(txtClearingFolderPath, 0, 1);
            clearingLayout.Controls.Add(btnClearingFolderDialog, 1, 1);
            clearingLayout.Dock = DockStyle.Fill;
            clearingLayout.Name = "clearingLayout";
            clearingLayout.RowCount = 2;
            clearingLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            clearingLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            clearingLayout.TabIndex = 0;
            //
            // lblClearingHint
            //
            lblClearingHint.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblClearingHint.AutoSize = true;
            clearingLayout.SetColumnSpan(lblClearingHint, 2);
            lblClearingHint.ForeColor = SystemColors.GrayText;
            lblClearingHint.Margin = new Padding(3, 0, 3, 8);
            lblClearingHint.Name = "lblClearingHint";
            lblClearingHint.TabIndex = 0;
            lblClearingHint.Text = "Duplicates and empty files will be searched in this folder and all its subfolders. Only files from this folder can be deleted.";
            //
            // txtClearingFolderPath
            //
            txtClearingFolderPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtClearingFolderPath.Name = "txtClearingFolderPath";
            txtClearingFolderPath.PlaceholderText = "Click \"Choose folder...\" to select a folder";
            txtClearingFolderPath.ReadOnly = true;
            txtClearingFolderPath.TabIndex = 1;
            //
            // btnClearingFolderDialog
            //
            btnClearingFolderDialog.AutoSize = true;
            btnClearingFolderDialog.MinimumSize = new Size(260, 52);
            btnClearingFolderDialog.Name = "btnClearingFolderDialog";
            btnClearingFolderDialog.TabIndex = 2;
            btnClearingFolderDialog.Text = "Choose folder...";
            btnClearingFolderDialog.UseVisualStyleBackColor = true;
            btnClearingFolderDialog.Click += btnClearingFolderDialog_Click;
            //
            // grpReference
            //
            grpReference.Controls.Add(referenceLayout);
            grpReference.Dock = DockStyle.Fill;
            grpReference.Name = "grpReference";
            grpReference.Padding = new Padding(12, 6, 12, 12);
            grpReference.TabIndex = 1;
            grpReference.TabStop = false;
            grpReference.Text = "Step 2. Reference folders (optional)";
            //
            // referenceLayout
            //
            referenceLayout.ColumnCount = 2;
            referenceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            referenceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            referenceLayout.Controls.Add(lblReferenceHint, 0, 0);
            referenceLayout.Controls.Add(listReferenceFolders, 0, 1);
            referenceLayout.Controls.Add(referenceButtons, 1, 1);
            referenceLayout.Dock = DockStyle.Fill;
            referenceLayout.Name = "referenceLayout";
            referenceLayout.RowCount = 2;
            referenceLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            referenceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            referenceLayout.TabIndex = 0;
            //
            // lblReferenceHint
            //
            lblReferenceHint.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblReferenceHint.AutoSize = true;
            referenceLayout.SetColumnSpan(lblReferenceHint, 2);
            lblReferenceHint.ForeColor = SystemColors.GrayText;
            lblReferenceHint.Margin = new Padding(3, 0, 3, 8);
            lblReferenceHint.Name = "lblReferenceHint";
            lblReferenceHint.TabIndex = 0;
            lblReferenceHint.Text = "Files in the folder to clean that already exist here will be found. Files in these folders are never changed or deleted.";
            //
            // listReferenceFolders
            //
            listReferenceFolders.Dock = DockStyle.Fill;
            listReferenceFolders.IntegralHeight = false;
            listReferenceFolders.Name = "listReferenceFolders";
            listReferenceFolders.TabIndex = 1;
            listReferenceFolders.SelectedIndexChanged += listReferenceFolders_SelectedIndexChanged;
            //
            // referenceButtons
            //
            referenceButtons.AutoSize = true;
            referenceButtons.Controls.Add(btnReferenceFolderDialog);
            referenceButtons.Controls.Add(btnRemoveReferenceFolder);
            referenceButtons.Controls.Add(btnClearReferenceFolders);
            referenceButtons.Dock = DockStyle.Fill;
            referenceButtons.FlowDirection = FlowDirection.TopDown;
            referenceButtons.Margin = new Padding(6, 0, 0, 0);
            referenceButtons.Name = "referenceButtons";
            referenceButtons.TabIndex = 2;
            referenceButtons.WrapContents = false;
            //
            // btnReferenceFolderDialog
            //
            btnReferenceFolderDialog.MinimumSize = new Size(260, 48);
            btnReferenceFolderDialog.AutoSize = true;
            btnReferenceFolderDialog.Name = "btnReferenceFolderDialog";
            btnReferenceFolderDialog.TabIndex = 0;
            btnReferenceFolderDialog.Text = "Add folders...";
            btnReferenceFolderDialog.UseVisualStyleBackColor = true;
            btnReferenceFolderDialog.Click += btnReferenceFolderDialog_Click;
            //
            // btnRemoveReferenceFolder
            //
            btnRemoveReferenceFolder.MinimumSize = new Size(260, 48);
            btnRemoveReferenceFolder.AutoSize = true;
            btnRemoveReferenceFolder.Name = "btnRemoveReferenceFolder";
            btnRemoveReferenceFolder.TabIndex = 1;
            btnRemoveReferenceFolder.Text = "Remove";
            btnRemoveReferenceFolder.UseVisualStyleBackColor = true;
            btnRemoveReferenceFolder.Click += btnRemoveReferenceFolder_Click;
            //
            // btnClearReferenceFolders
            //
            btnClearReferenceFolders.MinimumSize = new Size(260, 48);
            btnClearReferenceFolders.AutoSize = true;
            btnClearReferenceFolders.Name = "btnClearReferenceFolders";
            btnClearReferenceFolders.TabIndex = 2;
            btnClearReferenceFolders.Text = "Remove all";
            btnClearReferenceFolders.UseVisualStyleBackColor = true;
            btnClearReferenceFolders.Click += btnClearReferenceFolders_Click;
            //
            // scanPanel
            //
            scanPanel.AutoSize = true;
            scanPanel.Controls.Add(btnScan);
            scanPanel.Controls.Add(btnStopScan);
            scanPanel.Dock = DockStyle.Fill;
            scanPanel.Margin = new Padding(3, 8, 3, 8);
            scanPanel.Name = "scanPanel";
            scanPanel.TabIndex = 2;
            //
            // btnScan
            //
            btnScan.AutoSize = true;
            btnScan.Enabled = false;
            btnScan.Font = new Font(Font, FontStyle.Bold);
            btnScan.MinimumSize = new Size(360, 64);
            btnScan.Name = "btnScan";
            btnScan.TabIndex = 0;
            btnScan.Text = "Step 3. Find duplicates";
            btnScan.UseVisualStyleBackColor = true;
            btnScan.Click += btnScan_Click;
            //
            // btnStopScan
            //
            btnStopScan.AutoSize = true;
            btnStopScan.Enabled = false;
            btnStopScan.MinimumSize = new Size(200, 64);
            btnStopScan.Name = "btnStopScan";
            btnStopScan.TabIndex = 1;
            btnStopScan.Text = "Stop";
            btnStopScan.UseVisualStyleBackColor = true;
            btnStopScan.Click += btnStopScan_Click;
            //
            // grpResults
            //
            grpResults.Controls.Add(resultsLayout);
            grpResults.Dock = DockStyle.Fill;
            grpResults.Name = "grpResults";
            grpResults.Padding = new Padding(12, 6, 12, 12);
            grpResults.TabIndex = 3;
            grpResults.TabStop = false;
            grpResults.Text = "Step 4. Review and delete";
            //
            // resultsLayout
            //
            resultsLayout.ColumnCount = 2;
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            resultsLayout.Controls.Add(lblResultsHint, 0, 0);
            resultsLayout.Controls.Add(listFilesToDelete, 0, 1);
            resultsLayout.Controls.Add(resultButtons, 0, 2);
            resultsLayout.Controls.Add(deletePanel, 1, 2);
            resultsLayout.Controls.Add(lblSummary, 0, 3);
            resultsLayout.Dock = DockStyle.Fill;
            resultsLayout.Name = "resultsLayout";
            resultsLayout.RowCount = 4;
            resultsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            resultsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            resultsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            resultsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            resultsLayout.TabIndex = 0;
            //
            // lblResultsHint
            //
            lblResultsHint.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblResultsHint.AutoSize = true;
            resultsLayout.SetColumnSpan(lblResultsHint, 2);
            lblResultsHint.ForeColor = SystemColors.GrayText;
            lblResultsHint.Margin = new Padding(3, 0, 3, 8);
            lblResultsHint.Name = "lblResultsHint";
            lblResultsHint.TabIndex = 0;
            lblResultsHint.Text = "Only checked files will be deleted. Double-click a row to open the file together with its original to compare them.";
            //
            // listFilesToDelete
            //
            listFilesToDelete.CheckBoxes = true;
            listFilesToDelete.Columns.AddRange(new ColumnHeader[] { colFile, colSize, colReason });
            resultsLayout.SetColumnSpan(listFilesToDelete, 2);
            listFilesToDelete.Dock = DockStyle.Fill;
            listFilesToDelete.FullRowSelect = true;
            listFilesToDelete.GridLines = true;
            listFilesToDelete.Name = "listFilesToDelete";
            listFilesToDelete.ShowItemToolTips = true;
            listFilesToDelete.TabIndex = 1;
            listFilesToDelete.UseCompatibleStateImageBehavior = false;
            listFilesToDelete.View = View.Details;
            listFilesToDelete.ItemChecked += listFilesToDelete_ItemChecked;
            listFilesToDelete.SelectedIndexChanged += listFilesToDelete_SelectedIndexChanged;
            listFilesToDelete.DoubleClick += listFilesToDelete_DoubleClick;
            listFilesToDelete.KeyDown += listFilesToDelete_KeyDown;
            listFilesToDelete.Resize += listFilesToDelete_Resize;
            //
            // colFile
            //
            colFile.Text = "File to delete";
            colFile.Width = 800;
            //
            // colSize
            //
            colSize.Text = "Size";
            colSize.TextAlign = HorizontalAlignment.Right;
            colSize.Width = 160;
            //
            // colReason
            //
            colReason.Text = "Why (copy of which original)";
            colReason.Width = 520;
            //
            // resultButtons
            //
            resultButtons.AutoSize = true;
            resultButtons.Controls.Add(btnCheckAll);
            resultButtons.Controls.Add(btnUncheckAll);
            resultButtons.Controls.Add(btnShowInExplorer);
            resultButtons.Dock = DockStyle.Fill;
            resultButtons.Margin = new Padding(0, 6, 0, 0);
            resultButtons.Name = "resultButtons";
            resultButtons.TabIndex = 2;
            //
            // btnCheckAll
            //
            btnCheckAll.AutoSize = true;
            btnCheckAll.MinimumSize = new Size(200, 52);
            btnCheckAll.Name = "btnCheckAll";
            btnCheckAll.TabIndex = 0;
            btnCheckAll.Text = "Check all";
            btnCheckAll.UseVisualStyleBackColor = true;
            btnCheckAll.Click += btnCheckAll_Click;
            //
            // btnUncheckAll
            //
            btnUncheckAll.AutoSize = true;
            btnUncheckAll.MinimumSize = new Size(200, 52);
            btnUncheckAll.Name = "btnUncheckAll";
            btnUncheckAll.TabIndex = 1;
            btnUncheckAll.Text = "Uncheck all";
            btnUncheckAll.UseVisualStyleBackColor = true;
            btnUncheckAll.Click += btnUncheckAll_Click;
            //
            // btnShowInExplorer
            //
            btnShowInExplorer.AutoSize = true;
            btnShowInExplorer.MinimumSize = new Size(260, 52);
            btnShowInExplorer.Name = "btnShowInExplorer";
            btnShowInExplorer.TabIndex = 2;
            btnShowInExplorer.Text = "Show in Explorer";
            btnShowInExplorer.UseVisualStyleBackColor = true;
            btnShowInExplorer.Click += btnShowInExplorer_Click;
            //
            // deletePanel
            //
            deletePanel.AutoSize = true;
            deletePanel.Controls.Add(btnDeleteFiles);
            deletePanel.Controls.Add(chkRecycleBin);
            deletePanel.Dock = DockStyle.Fill;
            deletePanel.FlowDirection = FlowDirection.RightToLeft;
            deletePanel.Margin = new Padding(0, 6, 0, 0);
            deletePanel.Name = "deletePanel";
            deletePanel.TabIndex = 3;
            deletePanel.WrapContents = false;
            //
            // btnDeleteFiles
            //
            btnDeleteFiles.AutoSize = true;
            btnDeleteFiles.Font = new Font(Font, FontStyle.Bold);
            btnDeleteFiles.MinimumSize = new Size(320, 52);
            btnDeleteFiles.Name = "btnDeleteFiles";
            btnDeleteFiles.TabIndex = 1;
            btnDeleteFiles.Text = "Delete checked files";
            btnDeleteFiles.UseVisualStyleBackColor = true;
            btnDeleteFiles.Click += btnDeleteFiles_Click;
            //
            // chkRecycleBin
            //
            chkRecycleBin.Anchor = AnchorStyles.Left;
            chkRecycleBin.AutoSize = true;
            chkRecycleBin.Checked = true;
            chkRecycleBin.CheckState = CheckState.Checked;
            chkRecycleBin.Margin = new Padding(3, 3, 16, 3);
            chkRecycleBin.Name = "chkRecycleBin";
            chkRecycleBin.TabIndex = 0;
            chkRecycleBin.Text = "Move to Recycle Bin";
            chkRecycleBin.UseVisualStyleBackColor = true;
            //
            // lblSummary
            //
            lblSummary.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblSummary.AutoSize = true;
            resultsLayout.SetColumnSpan(lblSummary, 2);
            lblSummary.Margin = new Padding(3, 8, 3, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.TabIndex = 4;
            lblSummary.Text = "Nothing found yet.";
            //
            // statusStrip1
            //
            statusStrip1.ImageScalingSize = new Size(32, 32);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripProgressBar, toolStripStatusLabel });
            statusStrip1.Location = new Point(0, 1005);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1614, 42);
            statusStrip1.TabIndex = 1;
            //
            // toolStripProgressBar
            //
            toolStripProgressBar.Name = "toolStripProgressBar";
            toolStripProgressBar.Size = new Size(300, 30);
            //
            // toolStripStatusLabel
            //
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.AutoSize = false;
            toolStripStatusLabel.AutoToolTip = true;
            toolStripStatusLabel.Size = new Size(1200, 32);
            toolStripStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // clearingFolderBrowserDialog
            //
            clearingFolderBrowserDialog.Description = "Folder to clean";
            clearingFolderBrowserDialog.UseDescriptionForTitle = true;
            //
            // referenceFoldersBrowserDialog
            //
            referenceFoldersBrowserDialog.Description = "Reference folders (their files are never deleted)";
            referenceFoldersBrowserDialog.Multiselect = true;
            referenceFoldersBrowserDialog.UseDescriptionForTitle = true;
            //
            // MainFrm
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1614, 1047);
            Controls.Add(mainLayout);
            Controls.Add(statusStrip1);
            MinimumSize = new Size(1100, 900);
            Name = "MainFrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Duplicate deleter";
            mainLayout.ResumeLayout(false);
            mainLayout.PerformLayout();
            grpClearing.ResumeLayout(false);
            grpClearing.PerformLayout();
            clearingLayout.ResumeLayout(false);
            clearingLayout.PerformLayout();
            grpReference.ResumeLayout(false);
            referenceLayout.ResumeLayout(false);
            referenceLayout.PerformLayout();
            referenceButtons.ResumeLayout(false);
            referenceButtons.PerformLayout();
            scanPanel.ResumeLayout(false);
            scanPanel.PerformLayout();
            grpResults.ResumeLayout(false);
            resultsLayout.ResumeLayout(false);
            resultsLayout.PerformLayout();
            resultButtons.ResumeLayout(false);
            resultButtons.PerformLayout();
            deletePanel.ResumeLayout(false);
            deletePanel.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel mainLayout;
        private GroupBox grpClearing;
        private TableLayoutPanel clearingLayout;
        private Label lblClearingHint;
        private TextBox txtClearingFolderPath;
        private Button btnClearingFolderDialog;
        private GroupBox grpReference;
        private TableLayoutPanel referenceLayout;
        private Label lblReferenceHint;
        private ListBox listReferenceFolders;
        private FlowLayoutPanel referenceButtons;
        private Button btnReferenceFolderDialog;
        private Button btnRemoveReferenceFolder;
        private Button btnClearReferenceFolders;
        private FlowLayoutPanel scanPanel;
        private Button btnScan;
        private Button btnStopScan;
        private GroupBox grpResults;
        private TableLayoutPanel resultsLayout;
        private Label lblResultsHint;
        private ListView listFilesToDelete;
        private ColumnHeader colFile;
        private ColumnHeader colSize;
        private ColumnHeader colReason;
        private FlowLayoutPanel resultButtons;
        private Button btnCheckAll;
        private Button btnUncheckAll;
        private Button btnShowInExplorer;
        private FlowLayoutPanel deletePanel;
        private Button btnDeleteFiles;
        private CheckBox chkRecycleBin;
        private Label lblSummary;
        private StatusStrip statusStrip1;
        private ToolStripProgressBar toolStripProgressBar;
        private ToolStripStatusLabel toolStripStatusLabel;
        private FolderBrowserDialog clearingFolderBrowserDialog;
        private FolderBrowserDialog referenceFoldersBrowserDialog;
        private ToolTip toolTip;
    }
}
