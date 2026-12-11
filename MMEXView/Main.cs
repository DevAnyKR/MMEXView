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

        {

            SqliteHelper.connection = $"Data Source={filePath};Version=3;Read Only=True;";
            kryptonNavigator1.Pages[0].Text = Path.GetFileName(filePath);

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

        {
            using var dlg = new OpenFileDialog
            {
                Filter = "MMEX Database Files (*.mmb)|*.mmb|All Files (*.*)|*.*",
                Title = "Open MMEX Database"
            };

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            }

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