using System.Collections.Concurrent;
using WinComp.dto;
using WinComp.helpers;
using WinComp.logic;

namespace WinComp
{
    public partial class MainFrm : Form
    {
        private const int MaxErrorsInMessage = 20;
        private const int GWL_STYLE = -16;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        private CancellationTokenSource? cts;
        private bool isScanning;
        private int folderSelectionVersion;

        // found files are collected here by the scan thread and added to the list in batches
        private readonly ConcurrentQueue<FileDto> pendingFound = new();
        private readonly System.Windows.Forms.Timer flushTimer = new() { Interval = 200 };
        private bool suppressSummary;

        // folders of the last scan: the clearing folder first, then the reference folders
        private List<string> scannedRoots = new();

        public MainFrm()
        {
            InitializeComponent();

            toolStripProgressBar.Value = 0;
            toolStripStatusLabel.Text = "Choose the folder to clean to start.";

            // removing reference folders: context menu or Delete key
            var menu = new ContextMenuStrip();
            menu.Items.Add("Remove", null, (_, _) => RemoveSelectedReferenceFolder());
            listReferenceFolders.ContextMenuStrip = menu;
            listReferenceFolders.KeyDown += listReferenceFolders_KeyDown;
            listReferenceFolders.MouseDown += listReferenceFolders_MouseDown;

            toolTip.SetToolTip(btnClearingFolderDialog, "Select the folder where duplicates will be searched and deleted");
            toolTip.SetToolTip(btnReferenceFolderDialog, "Add folders with original files. They are only read, never changed");
            toolTip.SetToolTip(btnScan, "Search for duplicates and empty files. Nothing is deleted at this step");
            toolTip.SetToolTip(btnShowInExplorer, "Open Explorer with the selected file highlighted");
            toolTip.SetToolTip(chkRecycleBin, "If checked, files can be restored from the Recycle Bin. Otherwise they are deleted permanently");

            flushTimer.Tick += (_, _) => FlushFound();
            components?.Add(flushTimer);

            FormClosing += MainFrm_FormClosing;
            statusStrip1.Resize += (_, _) => FitStatusLabel();
            Shown += (_, _) => FitStatusLabel();

            // focus the first action, so the path box shows its hint
            ActiveControl = btnClearingFolderDialog;

            UpdateButtons();
            UpdateSummary();
        }

        /// <summary>
        /// The status text takes all the free space of the status bar. An auto sized label would be hidden
        /// completely by the status bar when a long text doesn't fit.
        /// </summary>
        private void FitStatusLabel()
        {
            int used = toolStripProgressBar.Width + toolStripProgressBar.Margin.Horizontal
                + toolStripStatusLabel.Margin.Horizontal + statusStrip1.Padding.Horizontal;
            toolStripStatusLabel.Width = Math.Max(50, statusStrip1.DisplayRectangle.Width - used);
        }

        #region Step 1: folder to clean

        private async void btnClearingFolderDialog_Click(object sender, EventArgs e)
        {
            if (clearingFolderBrowserDialog.ShowDialog() != DialogResult.OK)
            {
                // keep the previously selected folder
                return;
            }

            var path = clearingFolderBrowserDialog.SelectedPath;
            txtClearingFolderPath.Text = path;
            UpdateButtons();

            int version = ++folderSelectionVersion;
            toolStripStatusLabel.Text = "Counting files...";
            try
            {
                var count = await Task.Run(() => FileHelper.GetFiles(path).Count());
                if (version == folderSelectionVersion && !isScanning && !IsDisposed)
                    toolStripStatusLabel.Text = $"The folder to clean contains {count} files. Add reference folders if needed and click \"Find duplicates\".";
            }
            catch (Exception ex)
            {
                if (version == folderSelectionVersion && !isScanning && !IsDisposed)
                    toolStripStatusLabel.Text = $"Can't count files: {ex.Message}";
            }
        }

        #endregion

        #region Step 2: reference folders

        private void btnReferenceFolderDialog_Click(object sender, EventArgs e)
        {
            if (referenceFoldersBrowserDialog.ShowDialog() != DialogResult.OK)
                return;

            foreach (var path in referenceFoldersBrowserDialog.SelectedPaths)
            {
                bool exists = listReferenceFolders.Items
                    .Cast<string>()
                    .Any(x => string.Equals(FileHelper.NormalizeFolderPath(x), FileHelper.NormalizeFolderPath(path), StringComparison.OrdinalIgnoreCase));

                if (!exists)
                    listReferenceFolders.Items.Add(path);
            }

            UpdateButtons();
        }

        private void btnRemoveReferenceFolder_Click(object sender, EventArgs e)
        {
            RemoveSelectedReferenceFolder();
        }

        private void btnClearReferenceFolders_Click(object sender, EventArgs e)
        {
            if (isScanning)
                return;

            listReferenceFolders.Items.Clear();
            UpdateButtons();
        }

        private void listReferenceFolders_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void listReferenceFolders_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                RemoveSelectedReferenceFolder();
                e.Handled = true;
            }
        }

        private void listReferenceFolders_MouseDown(object? sender, MouseEventArgs e)
        {
            // select the item under the cursor before showing the context menu
            if (e.Button == MouseButtons.Right)
            {
                int index = listReferenceFolders.IndexFromPoint(e.Location);
                if (index != ListBox.NoMatches)
                    listReferenceFolders.SelectedIndex = index;
            }
        }

        private void RemoveSelectedReferenceFolder()
        {
            if (isScanning)
                return;

            int index = listReferenceFolders.SelectedIndex;
            if (index < 0)
                return;

            listReferenceFolders.Items.RemoveAt(index);
            if (listReferenceFolders.Items.Count > 0)
                listReferenceFolders.SelectedIndex = Math.Min(index, listReferenceFolders.Items.Count - 1);

            UpdateButtons();
        }

        #endregion

        #region Step 3: scan

        private async void btnScan_Click(object sender, EventArgs e)
        {
            if (isScanning)
                return;

            var pathToClear = txtClearingFolderPath.Text;
            var references = listReferenceFolders.Items.Cast<string>().ToList();

            var error = Logic.ValidateFolders(pathToClear, references);
            if (error != null)
            {
                MessageBox.Show(error, "Can't start search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listFilesToDelete.Items.Clear();
            pendingFound.Clear();
            scannedRoots = new List<string> { pathToClear };
            scannedRoots.AddRange(references);
            UpdateSummary();

            cts = new CancellationTokenSource();
            SetScanning(true);
            flushTimer.Start();

            try
            {
                var result = await Logic.ProcessAsync(
                    pathToClear,
                    references,
                    pendingFound.Enqueue,
                    SetProgressBar,
                    SetStatus,
                    cts.Token);

                if (IsDisposed)
                    return;

                FlushFound();
                toolStripProgressBar.Value = 0;
                toolStripStatusLabel.Text = result.FoundToDelete == 0
                    ? $"Done: {result.ProcessedFiles} files scanned, nothing found."
                    : $"Done: {result.ProcessedFiles} files scanned, {result.FoundToDelete} found. Review the list and click \"Delete checked files\".";

                if (result.Errors.Count > 0)
                    toolStripStatusLabel.Text += $" {result.Errors.Count} files or folders could not be read.";

                ShowErrors("Some files or folders were skipped", result.Errors);
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed)
                {
                    FlushFound();
                    toolStripProgressBar.Value = 0;
                    toolStripStatusLabel.Text = "Search stopped. The list contains only files found before stopping.";
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    FlushFound();
                    toolStripProgressBar.Value = 0;
                    toolStripStatusLabel.Text = "Search failed.";
                    MessageBox.Show(ex.Message, "Search failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                flushTimer.Stop();
                cts.Dispose();
                cts = null;
                if (!IsDisposed)
                    SetScanning(false);
            }
        }

        private void btnStopScan_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            toolStripStatusLabel.Text = "Stopping...";
        }

        private void MainFrm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            cts?.Cancel();
        }

        #endregion

        #region Step 4: results

        private void FlushFound()
        {
            if (pendingFound.IsEmpty || IsDisposed)
                return;

            var items = new List<ListViewItem>();
            while (pendingFound.TryDequeue(out var file))
                items.Add(CreateItem(file));

            suppressSummary = true;
            listFilesToDelete.BeginUpdate();
            try
            {
                listFilesToDelete.Items.AddRange(items.ToArray());
            }
            finally
            {
                listFilesToDelete.EndUpdate();
                suppressSummary = false;
            }

            // a vertical scroll bar may have appeared - fit the columns again
            listFilesToDelete_Resize(listFilesToDelete, EventArgs.Empty);

            UpdateSummary();
            UpdateButtons();
        }

        private ListViewItem CreateItem(FileDto file)
        {
            string reason = file is EmptyFileDto
                ? "Empty file (0 bytes)"
                : "Copy of " + string.Join(", ", file.Duplicates.Select(x => ShortenPath(x.Path, withRootName: true)));

            string fullReason = file is EmptyFileDto
                ? reason
                : "Copy of " + string.Join(", ", file.Duplicates.Select(x => x.Path));

            var item = new ListViewItem(ShortenPath(file.Path, withRootName: false))
            {
                Checked = true,
                Tag = file,
                ToolTipText = $"{file.Path}{Environment.NewLine}{fullReason}"
            };
            item.SubItems.Add(FormatSize(file.Length));
            item.SubItems.Add(reason);
            return item;
        }

        private IEnumerable<ListViewItem> ResultItems => listFilesToDelete.Items.Cast<ListViewItem>();

        private void listFilesToDelete_ItemChecked(object? sender, ItemCheckedEventArgs e)
        {
            if (!suppressSummary)
            {
                UpdateSummary();
                UpdateButtons();
            }
        }

        private void listFilesToDelete_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void listFilesToDelete_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                OpenSelectedWithOriginals();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.A && e.Control)
            {
                foreach (var item in ResultItems)
                    item.Selected = true;
                e.Handled = true;
            }
        }

        /// <summary>
        /// Path relative to the scanned folder that contains it: "sub\file.jpg" or, with root name, "Photos\sub\file.jpg".
        /// </summary>
        private string ShortenPath(string path, bool withRootName)
        {
            foreach (var root in scannedRoots)
            {
                if (!FileHelper.IsSameOrInside(path, root))
                    continue;

                var relative = Path.GetRelativePath(root, path);
                if (!withRootName)
                    return relative;

                var rootName = Path.GetFileName(root);
                return string.IsNullOrEmpty(rootName) ? Path.Combine(root, relative) : Path.Combine(rootName, relative);
            }

            return path;
        }

        private void listFilesToDelete_Resize(object? sender, EventArgs e)
        {
            // file and reason columns share the free space. When there is no vertical scroll bar yet,
            // its width is reserved: otherwise it appears later and causes a horizontal scroll bar
            const int WS_VSCROLL = 0x00200000;
            bool hasVScroll = (GetWindowLong(listFilesToDelete.Handle, GWL_STYLE) & WS_VSCROLL) != 0;
            int reserve = (hasVScroll ? 0 : SystemInformation.VerticalScrollBarWidth) + 4;
            int free = listFilesToDelete.ClientSize.Width - colSize.Width - reserve;
            colFile.Width = Math.Max(150, free * 45 / 100);
            colReason.Width = Math.Max(150, free - colFile.Width);
        }

        private void btnCheckAll_Click(object sender, EventArgs e) => SetAllChecked(true);

        private void btnUncheckAll_Click(object sender, EventArgs e) => SetAllChecked(false);

        private void SetAllChecked(bool value)
        {
            suppressSummary = true;
            listFilesToDelete.BeginUpdate();
            try
            {
                foreach (var item in ResultItems)
                    item.Checked = value;
            }
            finally
            {
                listFilesToDelete.EndUpdate();
                suppressSummary = false;
            }

            UpdateSummary();
            UpdateButtons();
        }

        private void btnShowInExplorer_Click(object sender, EventArgs e)
        {
            if (listFilesToDelete.SelectedItems.Count == 0 || listFilesToDelete.SelectedItems[0].Tag is not FileDto file)
                return;

            try
            {
                FileHelper.ShowInExplorer(file.Path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Can't open Explorer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listFilesToDelete_DoubleClick(object sender, EventArgs e)
        {
            OpenSelectedWithOriginals();
        }

        private void OpenSelectedWithOriginals()
        {
            if (listFilesToDelete.SelectedItems.Count == 0 || listFilesToDelete.SelectedItems[0].Tag is not FileDto item)
                return;

            var paths = new List<string> { item.Path };
            paths.AddRange(item.Duplicates.Select(x => x.Path));

            var errors = new List<string>();
            foreach (var path in paths)
            {
                try
                {
                    if (!File.Exists(path))
                    {
                        errors.Add($"{path}: file not found");
                        continue;
                    }

                    FileHelper.OpenFile(path);
                }
                catch (Exception ex)
                {
                    errors.Add($"{path}: {ex.Message}");
                }
            }

            ShowErrors("Can't open files", errors);
        }

        private async void btnDeleteFiles_Click(object sender, EventArgs e)
        {
            if (isScanning)
                return;

            var items = ResultItems.Where(x => x.Checked && x.Tag is FileDto { IsDeleted: false }).ToList();
            if (items.Count == 0)
            {
                MessageBox.Show("No files are checked.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool toRecycleBin = chkRecycleBin.Checked;
            long size = items.Sum(x => ((FileDto)x.Tag!).Length);
            string where = toRecycleBin
                ? "They will be moved to the Recycle Bin."
                : "They will be deleted PERMANENTLY and can't be restored.";

            if (MessageBox.Show(
                $"Delete {items.Count} files ({FormatSize(size)})?{Environment.NewLine}{Environment.NewLine}{where}"
                + $"{Environment.NewLine}{Environment.NewLine}Every file is compared with its original byte by byte first. Files that differ are not deleted.",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                toRecycleBin ? MessageBoxIcon.Question : MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            var deleted = new List<ListViewItem>();
            var rejected = new List<(ListViewItem Item, string Reason)>();
            var errors = new List<string>();
            bool cancelled = false;

            cts = new CancellationTokenSource();
            var token = cts.Token;
            SetScanning(true);
            try
            {
                // verifying reads whole files - not on the UI thread
                var files = items.Select(x => (Item: x, File: (FileDto)x.Tag!)).ToList();
                await Task.Run(() =>
                {
                    long done = 0;
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    long lastStatus = long.MinValue;
                    for (int i = 0; i < files.Count; i++)
                    {
                        var (item, file) = files[i];
                        if (token.IsCancellationRequested)
                        {
                            cancelled = true;
                            break;
                        }

                        if (sw.ElapsedMilliseconds - lastStatus >= 100)
                        {
                            lastStatus = sw.ElapsedMilliseconds;
                            SetStatus($"Checking and deleting file {i + 1} of {files.Count}: {file.Path}");
                        }
                        try
                        {
                            file.DeleteFromPC(toRecycleBin, token);
                            lock (deleted)
                                deleted.Add(item);
                        }
                        catch (OperationCanceledException)
                        {
                            // Stop button or "Cancel" in the system dialog
                            cancelled = true;
                            break;
                        }
                        catch (VerificationFailedException ex)
                        {
                            lock (rejected)
                                rejected.Add((item, ex.Message));
                            lock (errors)
                                errors.Add($"{file.Path}: not deleted, {ex.Message}");
                        }
                        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
                        {
                            lock (errors)
                                errors.Add($"{file.Path}: {ex.Message}");
                        }

                        done += file.Length;
                        SetProgressBar(Logic.GetProgress(done, size));
                    }
                });
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }
            finally
            {
                cts.Dispose();
                cts = null;
            }

            if (IsDisposed)
                return;

            suppressSummary = true;
            listFilesToDelete.BeginUpdate();
            try
            {
                foreach (var item in deleted)
                    listFilesToDelete.Items.Remove(item);

                foreach (var (item, reason) in rejected)
                {
                    item.Checked = false;
                    item.ForeColor = Color.Red;
                    var shortReason = reason;
                    foreach (var original in ((FileDto)item.Tag!).Duplicates)
                        shortReason = shortReason.Replace(original.Path, ShortenPath(original.Path, withRootName: true));
                    item.SubItems[colReason.Index].Text = "NOT deleted: " + shortReason;
                    item.ToolTipText = ((FileDto)item.Tag!).Path + Environment.NewLine + "NOT deleted: " + reason;
                }
            }
            finally
            {
                listFilesToDelete.EndUpdate();
                suppressSummary = false;
            }

            toolStripProgressBar.Value = 0;
            SetScanning(false);

            long freed = deleted.Sum(x => ((FileDto)x.Tag!).Length);
            toolStripStatusLabel.Text = (cancelled ? "Deleting stopped. " : "")
                + $"Deleted {deleted.Count} files, {FormatSize(freed)} freed"
                + (toRecycleBin ? " (moved to the Recycle Bin)." : ".")
                + (rejected.Count > 0 ? $" {rejected.Count} files differ from the original and were kept (shown in red)." : "")
                + (errors.Count > rejected.Count ? $" {errors.Count - rejected.Count} files could not be deleted." : "");
            ShowErrors("Some files were not deleted", errors);
        }

        private void UpdateSummary()
        {
            int total = listFilesToDelete.Items.Count;
            if (total == 0)
            {
                lblSummary.Text = isScanning ? "Searching..." : "Nothing found yet.";
                return;
            }

            var files = ResultItems.Select(x => (Item: x, File: (FileDto)x.Tag!)).ToList();
            int empty = files.Count(x => x.File is EmptyFileDto);
            var checkedFiles = files.Where(x => x.Item.Checked).ToList();
            long checkedSize = checkedFiles.Sum(x => x.File.Length);

            lblSummary.Text = $"Found: {total - empty} duplicates and {empty} empty files.   "
                + $"Checked for deletion: {checkedFiles.Count} files, {FormatSize(checkedSize)} will be freed.";
        }

        #endregion

        private void SetScanning(bool scanning)
        {
            isScanning = scanning;
            UpdateButtons();
            UpdateSummary();
        }

        private void UpdateButtons()
        {
            bool hasResults = listFilesToDelete.Items.Count > 0;
            bool hasSelection = listFilesToDelete.SelectedItems.Count > 0;
            bool hasChecked = listFilesToDelete.CheckedItems.Count > 0;

            btnClearingFolderDialog.Enabled = !isScanning;
            btnReferenceFolderDialog.Enabled = !isScanning;
            btnRemoveReferenceFolder.Enabled = !isScanning && listReferenceFolders.SelectedIndex >= 0;
            btnClearReferenceFolders.Enabled = !isScanning && listReferenceFolders.Items.Count > 0;
            listReferenceFolders.ContextMenuStrip!.Enabled = !isScanning;

            btnScan.Enabled = !isScanning && !string.IsNullOrEmpty(txtClearingFolderPath.Text);
            btnStopScan.Enabled = isScanning;

            btnCheckAll.Enabled = !isScanning && hasResults;
            btnUncheckAll.Enabled = !isScanning && hasResults;
            btnShowInExplorer.Enabled = hasSelection;
            btnDeleteFiles.Enabled = !isScanning && hasChecked;
            chkRecycleBin.Enabled = !isScanning;
        }

        private static string FormatSize(long bytes)
        {
            string[] units = ["bytes", "KB", "MB", "GB", "TB"];
            double size = bytes;
            int unit = 0;
            while (size >= 1024 && unit < units.Length - 1)
            {
                size /= 1024;
                unit++;
            }

            return unit == 0 ? $"{bytes} bytes" : $"{size:0.##} {units[unit]}";
        }

        private static void ShowErrors(string caption, List<string> errors)
        {
            if (errors.Count == 0)
                return;

            var text = string.Join(Environment.NewLine, errors.Take(MaxErrorsInMessage));
            if (errors.Count > MaxErrorsInMessage)
                text += Environment.NewLine + $"... and {errors.Count - MaxErrorsInMessage} more";

            MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Runs an action on the UI thread without blocking the caller. Does nothing if the form is closed.
        /// </summary>
        private void PostToUi(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(() =>
                {
                    if (!IsDisposed)
                        action();
                });
            }
            catch (Exception ex) when (ex is ObjectDisposedException or InvalidOperationException)
            {
                // the form was closed between the check and the call
            }
        }

        internal void SetProgressBar(int percent)
        {
            PostToUi(() => toolStripProgressBar.Value = Math.Clamp(percent, toolStripProgressBar.Minimum, toolStripProgressBar.Maximum));
        }

        internal void SetStatus(string status)
        {
            PostToUi(() => toolStripStatusLabel.Text = status);
        }
    }
}
