using System.Data;
using System.Data.SQLite;

namespace MMEXView.Data.Transactions
{
    public partial class TransactionsGrid : UserControl
    {
        private DataSet? _dataSet;
        private readonly System.Windows.Forms.Timer _searchTimer;
        private Font? _boldFont;
        private Font? _cachedBaseFont;

        // 자주 쓰는 색상은 미리 캐싱
        private static readonly Color DepositBackColor = Color.FromArgb(200, 255, 200);
        private static readonly Color WithdrawalBackColor = Color.FromArgb(255, 200, 200);
        private static readonly Color TransferBackColor = Color.FromArgb(200, 200, 255);

        public TransactionsGrid()
        {
            InitializeComponent();

            _searchTimer = new System.Windows.Forms.Timer { Interval = 220 };
            _searchTimer.Tick += SearchTimer_Tick;

            txtSearch.TextChanged += txtSearch_TextChanged;
            kryptonDataGridView1.SelectionChanged += KryptonDataGridView1_SelectionChanged;
            kryptonDataGridView1.CellFormatting += KryptonDataGridView1_CellFormatting;
            kryptonDataGridView1.FontChanged += (_, _) => ResetFontCache();
            Disposed += TransactionsGrid_Disposed;
        }

        public async Task LoadDatabaseAsync(string filePath, CancellationToken cancellationToken = default)
        {
            var dataSet = await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var ds = new DataSet();
                using var conn = new SQLiteConnection($"Data Source={filePath};Version=3;Read Only=True;");
                conn.Open();

                var sql = TransactionsSql.All.Replace("{CATEG_DELIMITER}", " > ");

                using var cmd = new SQLiteCommand(sql, conn);
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(ds, "Transactions");

                return ds;
            }, cancellationToken);

            if (IsDisposed || Disposing)
            {
                dataSet.Dispose();
                return;
            }

            BindDataSet(dataSet);
        }

        private void TransactionsGrid_Disposed(object? sender, EventArgs e)
        {
            _searchTimer.Stop();
            _searchTimer.Tick -= SearchTimer_Tick;
            _searchTimer.Dispose();
            ResetFontCache();
            _dataSet?.Dispose();
        }

        private void SetupGridColumns()
        {
            var displayColumns = new[]
            {
                "TRANSID", "TRANSDATE", "TRANSACTIONNUMBER", "ACCOUNTNAME",
                "PAYEENAME", "STATUS", "CATEGFULLNAME", "GROUPTAG",
                "WITHDRAWAL", "DEPOSIT", "NOTES", "GROUPSPLITNOTES", "LASTUPDATEDTIME"
            };

            // 1. 모든 컬럼 숨기기 및 기본 설정
            foreach (DataGridViewColumn col in kryptonDataGridView1.Columns)
            {
                col.Visible = false;
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // 2. 표시할 컬럼만 켜고, 헤더 텍스트 및 순서 지정
            for (int i = 0; i < displayColumns.Length; i++)
            {
                string colName = displayColumns[i];

                if (kryptonDataGridView1.Columns.Contains(colName))
                {
                    var col = kryptonDataGridView1.Columns[colName]!;
                    col.Visible = true;
                    col.DisplayIndex = i;

                    col.HeaderText = colName switch
                    {
                        "TRANSID" => "ID",
                        "TRANSDATE" => "Date",
                        "TRANSACTIONNUMBER" => "Number",
                        "ACCOUNTNAME" => "Account",
                        "PAYEENAME" => "Payee",
                        "STATUS" => "Status",
                        "CATEGFULLNAME" => "Category",
                        "GROUPTAG" => "Tags",
                        "WITHDRAWAL" => "Withdrawal",
                        "DEPOSIT" => "Deposit",
                        "NOTES" => "Note",
                        "GROUPSPLITNOTES" => "Split Notes",
                        "LASTUPDATEDTIME" => "Last Update",
                        _ => colName
                    };

                    if (colName == "WITHDRAWAL" || colName == "DEPOSIT")
                    {
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        col.Width = 100;
                    }
                    else if (colName == "TRANSDATE" || colName == "TRANSID" || colName == "STATUS" ||
                             colName == "LASTUPDATEDTIME" || colName == "ACCOUNTNAME" || colName == "PAYEENAME")
                    {
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                    }
                    else if (colName == "NOTES" || colName == "GROUPSPLITNOTES")
                    {
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        col.MinimumWidth = 200;
                    }
                    else
                    {
                        col.Width = 100;
                    }
                }
            }

            kryptonDataGridView1.Enabled = true;
            kryptonDataGridView1.ReadOnly = true;
            kryptonDataGridView1.AllowUserToAddRows = false;
            kryptonDataGridView1.AllowUserToDeleteRows = false;
            kryptonDataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;
            kryptonDataGridView1.RowHeadersVisible = true;
            kryptonDataGridView1.SelectionMode = DataGridViewSelectionMode.RowHeaderSelect;
            kryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }

        private void BindDataSet(DataSet newDataSet)
        {
            _searchTimer.Stop();
            txtSearch.TextChanged -= txtSearch_TextChanged;
            txtSearch.Clear();
            txtSearch.TextChanged += txtSearch_TextChanged;

            var oldDataSet = _dataSet;
            _dataSet = newDataSet;

            var table = _dataSet.Tables["Transactions"];
            if (table == null) return;

            kryptonDataGridView1.SuspendLayout();
            try
            {
                kryptonDataGridView1.DataSource = null;
                kryptonDataGridView1.DataSource = table;
                SetupGridColumns();
            }
            finally
            {
                kryptonDataGridView1.ResumeLayout(true);
            }

            oldDataSet?.Dispose();
        }

        private Font GetBoldFont(Font baseFont)
        {
            if (_boldFont == null || _cachedBaseFont != baseFont)
            {
                _boldFont?.Dispose();
                _cachedBaseFont = baseFont;
                _boldFont = new Font(baseFont, baseFont.Style | FontStyle.Bold);
            }
            return _boldFont;
        }

        private void ResetFontCache()
        {
            _boldFont?.Dispose();
            _boldFont = null;
            _cachedBaseFont = null;
        }

        private void ApplySearchFilter()
        {
            if (_dataSet == null || !_dataSet.Tables.Contains("Transactions"))
                return;

            var keyword = txtSearch.Text.Trim();
            var master = _dataSet.Tables["Transactions"]!;

            if (string.IsNullOrEmpty(keyword))
            {
                if (!string.IsNullOrEmpty(master.DefaultView.RowFilter))
                    master.DefaultView.RowFilter = "";
                return;
            }

            var searchCols = new[]
            {
                "TRANSACTIONNUMBER", "ACCOUNTNAME", "PAYEENAME", "STATUS",
                "CATEGFULLNAME", "GROUPTAG", "NOTES", "GROUPSPLITNOTES"
            };

            var activeCols = searchCols.Where(c => master.Columns.Contains(c)).ToArray();
            if (activeCols.Length == 0)
                return;

            var matchedIds = new List<string>();
            var seenIds = new HashSet<string>();

            foreach (DataRow row in master.Rows)
            {
                bool matched = false;
                foreach (var colName in activeCols)
                {
                    var val = row[colName];
                    if (val != null && val != DBNull.Value &&
                        val.ToString()!.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    {
                        matched = true;
                        break;
                    }
                }

                if (matched && master.Columns.Contains("TRANSID"))
                {
                    var idStr = row["TRANSID"]?.ToString();
                    if (!string.IsNullOrEmpty(idStr) && seenIds.Add(idStr))
                    {
                        matchedIds.Add(idStr);
                    }
                }
            }

            master.DefaultView.RowFilter = matchedIds.Count > 0
                ? $"TRANSID IN ({string.Join(",", matchedIds)})"
                : "1=0";
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void SearchTimer_Tick(object? sender, EventArgs e)
        {
            _searchTimer.Stop();
            ApplySearchFilter();
        }

        private void KryptonDataGridView1_SelectionChanged(object? sender, EventArgs e)
        {
            if (kryptonDataGridView1.Columns.Count == 0 ||
                !kryptonDataGridView1.Columns.Contains("NOTES") ||
                !kryptonDataGridView1.Columns.Contains("GROUPSPLITNOTES") ||
                kryptonDataGridView1.CurrentRow == null)
            {
                richDetailNote.Clear();
                return;
            }

            var row = kryptonDataGridView1.CurrentRow;
            string note = row.Cells["NOTES"].Value?.ToString() ?? "";
            string splitNote = row.Cells["GROUPSPLITNOTES"].Value?.ToString() ?? "";

            richDetailNote.Clear();

            if (!string.IsNullOrWhiteSpace(note) && !string.IsNullOrWhiteSpace(splitNote))
                richDetailNote.Text = $"{note}\r\n{splitNote}";
            else if (!string.IsNullOrWhiteSpace(splitNote))
                richDetailNote.Text = splitNote;
            else
                richDetailNote.Text = note;
        }

        private void KryptonDataGridView1_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var dgv = kryptonDataGridView1;
            string columnName = dgv.Columns[e.ColumnIndex].Name;
            var row = dgv.Rows[e.RowIndex];

            if (columnName == "TRANSID")
            {
                if (dgv.Columns.Contains("TRANSCODE"))
                {
                    string transCode = row.Cells["TRANSCODE"].Value?.ToString() ?? "";

                    Color backColor = transCode switch
                    {
                        "Deposit"    => DepositBackColor,
                        "Withdrawal" => WithdrawalBackColor,
                        "Transfer"   => TransferBackColor,
                        _            => Color.White
                    };

                    e.CellStyle.BackColor = backColor;
                    e.CellStyle.SelectionBackColor = backColor;
                }
                return;
            }

            if (columnName == "TRANSDATE" || columnName == "LASTUPDATEDTIME")
            {
                var value = e.Value;
                if (value == null || value == DBNull.Value) return;

                if (DateTime.TryParse(value.ToString(), out DateTime dt))
                {
                    e.Value = dt.ToString("yyyy-MM-dd HH:mm:ss");
                    e.FormattingApplied = true;
                }
            }

            if (columnName == "WITHDRAWAL" || columnName == "DEPOSIT")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    if (decimal.TryParse(e.Value.ToString(), out decimal amount))
                    {
                        e.Value = amount.ToString("#,##0.####################");
                        e.FormattingApplied = true;
                    }
                }
            }

            if (dgv.Columns.Contains("COLOR"))
            {
                var colorValue = row.Cells["COLOR"].Value;
                if (colorValue != null && colorValue != DBNull.Value)
                {
                    if (int.TryParse(colorValue.ToString(), out int colorId) && colorId >= 1 && colorId <= 7)
                    {
                        Color rowColor = Data.Options.OptionsDac.GetColorbyUserColor(colorId);
                        if (rowColor != Color.Transparent)
                        {
                            e.CellStyle.BackColor = rowColor;
                            e.CellStyle.SelectionBackColor = rowColor;
                        }
                    }
                }
            }

            if (dgv.Columns.Contains("STATUS"))
            {
                string status = row.Cells["STATUS"].Value?.ToString()?.Trim() ?? "";
                if (!string.Equals(status, "R", StringComparison.OrdinalIgnoreCase))
                {
                    var baseFont = e.CellStyle?.Font ?? row.DefaultCellStyle.Font ?? dgv.Font;
                    e.CellStyle!.Font = GetBoldFont(baseFont);
                }
            }
        }
    }
}