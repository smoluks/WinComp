using WinComp.dto;
using WinComp.helpers;
using WinComp.logic;

namespace WinComp
{
    public partial class MainFrm : Form
    {
        public MainFrm()
        {
            InitializeComponent();

            toolStripProgressBar.Value = 0;
            toolStripStatusLabel.Text = "";
        }

        private void btnClearingFolderDialog_Click(object sender, EventArgs e)
        {
            if (clearingFolderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                txtClearingFolderPath.Text = clearingFolderBrowserDialog.SelectedPath;

                var count = FileHelper.GetFilesCount(clearingFolderBrowserDialog.SelectedPath);
                toolStripStatusLabel.Text = $"Found {count} files in clearing directory";
                btnScan.Enabled = true;
            }
            else
            {
                btnScan.Enabled = false;
            }
        }

        private void btnReferenceFolderDialog_Click(object sender, EventArgs e)
        {
            if (referenceFoldersBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                listReferenceFolders.Items.AddRange(referenceFoldersBrowserDialog.SelectedPaths);
            }
        }

        CancellationTokenSource? cts;
        private async void btnScan_Click(object sender, EventArgs e)
        {
            listFilesToDelete.Items.Clear();

            using (cts = new CancellationTokenSource())
            {
                if (string.IsNullOrEmpty(clearingFolderBrowserDialog.SelectedPath))
                {
                    return;
                }

                btnStopScan.Enabled = true;

                await Logic.ProcessAsync(
                                    clearingFolderBrowserDialog.SelectedPath,
                                    referenceFoldersBrowserDialog.SelectedPaths,
                                    AddToDeleteList,
                                    SetProgressBar,
                                    SetStatus,
                                    cts.Token);

                btnStopScan.Enabled = false;
                SetProgressBar(0);
                SetStatus("");
            }
        }

        private void btnStopScan_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
        }

        private void btnDeleteFiles_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show(
                $"Delete {listFilesToDelete.Items.Count} files?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            foreach (var item in listFilesToDelete.Items)
            {
                var file = item as FileDto;

                file?.DeleteFromPC();
            }
        }

        private void listFilesToDelete_DoubleClick(object sender, EventArgs e)
        {
            FileDto? item = listFilesToDelete.SelectedItem as FileDto;
            if (item == null)
                return;

            if (!File.Exists(item.Path))
                throw new FileNotFoundException(item.Path);

            FileHelper.RunCommandInOS(item.Path);

            foreach (var duple in item.Duples)
            {
                if (!File.Exists(duple.Path))
                    throw new FileNotFoundException(duple.Path);

                FileHelper.RunCommandInOS(duple.Path);
            }
        }

        internal void SetProgressBar(int percent)
        {
            if (IsDisposed)
                return;

            Invoke(new MethodInvoker(delegate { toolStripProgressBar.Value = percent; }));
        }

        internal void SetStatus(string status)
        {
            if (IsDisposed)
                return;

            Invoke(new MethodInvoker(delegate { toolStripStatusLabel.Text = status; }));
        }

        internal void AddToDeleteList(FileDto file)
        {
            if (IsDisposed)
                return;

            Invoke(new MethodInvoker(delegate { listFilesToDelete.Items.Add(file); }));
        }
    }
}
