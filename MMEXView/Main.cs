using Krypton.Toolkit;
using MMEXView.Data;
=========
using MMEXView.Data.Transactions;
>>>>>>>>> Temporary merge branch 2

namespace MMEXView
{
    public partial class Main : KryptonForm
    {
        private CancellationTokenSource? _loadCts;

        public Main()
        {
        private async Task OpenDatabaseAsync(string filePath)
        {
            _loadCts?.Cancel();
            _loadCts?.Dispose();
            _loadCts = new CancellationTokenSource();

            var grid = kryptonNavigator1.Pages[0].Controls
        .OfType<Data.Transactions.TransactionsGrid>().FirstOrDefault();
            if (grid == null) return;

            SqliteHelper.connection = $"Data Source={filePath};Version=3;Read Only=True;";
            kryptonNavigator1.Pages[0].Text = Path.GetFileName(filePath);
            grid.LoadDatabase(filePath);
            try
            {
                await transactionsGrid1.LoadDatabaseAsync(filePath, _loadCts.Token);

                Properties.Settings.Default.LastDatabasePath = filePath;
                Properties.Settings.Default.Save();
            }
        private TransactionsGrid? GetTransactionsGrid()
        {
            if (kryptonNavigator1.Pages.Count == 0)
                return null;

            return kryptonNavigator1.Pages[0].Controls
                .OfType<TransactionsGrid>()
                .FirstOrDefault();
        }

        private async Task OpenDatabaseAsync(string filePath)
        {
            var grid = GetTransactionsGrid();
            if (grid == null)
            {
        private async void openToolStripMenuItem_Click(object sender, EventArgs e)
                    this,
                    "Transactions grid not found.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            _loadCts?.Cancel();

            await OpenDatabaseAsync(dlg.FileName);
        }

        private async void Main_Load(object sender, EventArgs e)
            if (kryptonNavigator1.Pages.Count > 0)
            {
                kryptonNavigator1.Pages[0].Text = Path.GetFileName(filePath);
            }

            try
            {
                await grid.LoadDatabaseAsync(filePath, _loadCts.Token);

                Properties.Settings.Default.LastDatabasePath = filePath;
                Properties.Settings.Default.Save();
            }
            catch (OperationCanceledException)
            {
                // 다른 DB를 다시 열어 이전 로딩이 취소된 경우 무시
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"Failed to load database.\r\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void openToolStripMenuItem_Click(object sender, EventArgs e)
>>>>>>>>> Temporary merge branch 2
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "MMEX Database Files (*.mmb)|*.mmb|All Files (*.*)|*.*",
                Title = "Open MMEX Database"
            };

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

<<<<<<<<< Temporary merge branch 1
            var grid = kryptonNavigator1.Pages[0].Controls.OfType<Data.Transactions.TransactionsGrid>().FirstOrDefault();

            if (grid == null)
            {
                MessageBox.Show(this, "Transactions grid not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ★ 여기 추가: OptionsDac 등에서 사용할 전역 연결 문자열 설정
            SqliteHelper.connection = $"Data Source={dlg.FileName};Version=3;Read Only=True;";

            kryptonNavigator1.Pages[0].Text = Path.GetFileName(dlg.FileName);
            grid.LoadDatabase(dlg.FileName);

            Properties.Settings.Default.LastDatabasePath = dlg.FileName;
            Properties.Settings.Default.Save();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            string lastPath = Properties.Settings.Default.LastDatabasePath;

            if(!string.IsNullOrEmpty(lastPath) && File.Exists(lastPath))
            {
                OpenDatabase(lastPath);
            }
        }
=========
            await OpenDatabaseAsync(dlg.FileName);
        }

        private async void Main_Load(object sender, EventArgs e)
        {
            string lastPath = Properties.Settings.Default.LastDatabasePath;

            {
            }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _loadCts?.Cancel();
            _loadCts?.Dispose();
            base.OnFormClosing(e);
        }
    }
}