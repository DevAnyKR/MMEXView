using Krypton.Toolkit;

using MMEXView.Data;
using MMEXView.Data.Transactions;

namespace MMEXView
{
    public partial class Main : KryptonForm
    {
        private CancellationTokenSource? _loadCts;

        public Main()
        {
            InitializeComponent();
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
                MessageBox.Show(
                    this,
                    "Transactions grid not found.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            _loadCts?.Cancel();
            _loadCts?.Dispose();
            _loadCts = new CancellationTokenSource();

            SqliteHelper.connection = $"Data Source={filePath};Version=3;Read Only=True;";
            kryptonNavigator1.Pages[0].Text = Path.GetFileName(filePath);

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
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "MMEX Database Files (*.mmb)|*.mmb|All Files (*.*)|*.*",
                Title = "Open MMEX Database"
            };

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            await OpenDatabaseAsync(dlg.FileName);
        }

        private async void Main_Load(object sender, EventArgs e)
        {
            string lastPath = Properties.Settings.Default.LastDatabasePath;

            if (!string.IsNullOrEmpty(lastPath) && File.Exists(lastPath))
            {
                await OpenDatabaseAsync(lastPath);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _loadCts?.Cancel();
            _loadCts?.Dispose();
            base.OnFormClosing(e);
        }
    }
}