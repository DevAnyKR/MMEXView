using System.Data;

using Krypton.Navigator;
using Krypton.Toolkit;

using MMEXView.Data;

namespace MMEXView
{
    public partial class Main : KryptonForm
    {
        private CancellationTokenSource? _loadCts;

        public Main()
        {
            InitializeComponent();
        }

        private async Task OpenDatabaseAsync(string filePath)
        {
            _loadCts?.Cancel();
            _loadCts?.Dispose();
            _loadCts = new CancellationTokenSource();

            SqliteHelper.connection = $"Data Source={filePath};Version=3;Read Only=True;";

            if (kryptonNavigator1.Pages.Count > 0)
            {
                kryptonNavigator1.Pages[0].Text = Path.GetFileName(filePath);
            }

            try
            {
                await transactionsGrid1.LoadDatabaseAsync(filePath, _loadCts.Token);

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

        /// <summary>
        /// 테이블 이름에 해당하는 페이지를 찾아 재사용하거나 새로 생성하여 그리드에 표시
        /// </summary>
        private void ShowTablePage(string tableName)
        {
            // 같은 테이블의 페이지가 이미 있으면 재사용
            KryptonPage? page = kryptonNavigator1.Pages
                .FirstOrDefault(p => p.UniqueName == tableName);

            if (page == null)
            {
                page = new KryptonPage
                {
                    Text = tableName,
                    UniqueName = tableName
                };

                var grid = new KryptonDataGridView
                {
                    Dock = DockStyle.Fill,
                    AutoGenerateColumns = true,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    RowHeadersVisible = false,
                    Name = "dataGrid",
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
                };

                page.Controls.Add(grid);
                kryptonNavigator1.Pages.Add(page);

                // 데이터 로드 (최초 생성 시에만)
                try
                {
                    grid.DataSource = LoadTableData(tableName);
                    ApplyColumnWidths(grid, tableName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        this,
                        $"Failed to load table '{tableName}'.\r\n{ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

            kryptonNavigator1.SelectedPage = page;
        }

        private void ApplyColumnWidths(KryptonDataGridView grid, string tableName)
        {
            switch (tableName)
            {
                case "CATEGORY_V1":
                case "PAYEE_V1":
                case "CURRENCYFORMATS_V1":
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    break;
                case "INFOTABLE_V1":
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    SetFillColumns(grid, ("INFOID", 15), ("INFONAME", 30));
                    break;
                case "ACCOUNTLIST_V1":
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    break;

                case "CHECKINGACCOUNT_V1":
                    SetFillColumns(grid, ("TRANSCODE", 10), ("TRANSAMOUNT", 15), ("NOTES", 40), ("CATEGNAME", 20));
                    break;
                default:
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    break;
            }
        }

        private void SetFillColumns(KryptonDataGridView grid, params (string column, int weight)[] columns)
        {
            foreach (var (column, weight) in columns)
            {
                if (grid.Columns[column] is DataGridViewColumn col)
                {
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    col.FillWeight = weight;
                }
            }
        }

        /// <summary>
        /// 지정한 테이블의 데이터를 DataTable로 로드
        /// </summary>
        private DataTable LoadTableData(string tableName)
        {
            using var conn = new System.Data.SQLite.SQLiteConnection(SqliteHelper.connection);
            conn.Open();

            // 테이블 이름은 내부 상수에서만 전달되므로 SQL 인젝션 위험 없음
            string sql = $"SELECT * FROM {tableName}";

            using var cmd = new System.Data.SQLite.SQLiteCommand(sql, conn);
            using var adapter = new System.Data.SQLite.SQLiteDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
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

        private async void toolRefresh_Click(object sender, EventArgs e)
        {
            string lastPath = Properties.Settings.Default.LastDatabasePath;

            if (string.IsNullOrEmpty(lastPath) || !File.Exists(lastPath))
            {
                MessageBox.Show(
                    this,
                    "No recent database file found.\r\nPlease open a database first.",
                    "Refresh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            await OpenDatabaseAsync(lastPath);

            // 모든 테이블 페이지 새로고침
            foreach (KryptonPage page in kryptonNavigator1.Pages)
            {
                if (page.Controls["dataGrid"] is KryptonDataGridView grid)
                {
                    try
                    {
                        grid.DataSource = LoadTableData(page.UniqueName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            this,
                            $"Failed to refresh table '{page.UniqueName}'.\r\n{ex.Message}",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void menuSelectTableACCOUNTLIST_V1_Click(object sender, EventArgs e)
        {
            ShowTablePage("ACCOUNTLIST_V1");
        }

        private void menuSelectTableCHECKINGACCOUNT_V1_Click(object sender, EventArgs e)
        {
            ShowTablePage("CHECKINGACCOUNT_V1");
        }

        private void menuSelectTableCATEGORY_V1_Click(object sender, EventArgs e)
        {
            ShowTablePage("CATEGORY_V1");
        }

        private void menuSelectTableINFOTABLE_V1_Click(object sender, EventArgs e)
        {
            ShowTablePage("INFOTABLE_V1");
        }
    }
}