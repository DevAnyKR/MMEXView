using Krypton.Toolkit;

using MMEXView.Data;

namespace MMEXView
{
    public partial class Main : KryptonForm
    {
        public Main()
        {
            InitializeComponent();
        }

        private void OpenDatabase(string filePath)
        {
            var grid = kryptonNavigator1.Pages[0].Controls
        .OfType<Data.Transactions.TransactionsGrid>().FirstOrDefault();
            if (grid == null) return;

            SqliteHelper.connection = $"Data Source={filePath};Version=3;Read Only=True;";
            kryptonNavigator1.Pages[0].Text = Path.GetFileName(filePath);
            grid.LoadDatabase(filePath);

            Properties.Settings.Default.LastDatabasePath = filePath;
            Properties.Settings.Default.Save();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "MMEX Database Files (*.mmb)|*.mmb|All Files (*.*)|*.*",
                Title = "Open MMEX Database"
            };

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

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
    }
}