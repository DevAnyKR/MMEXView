using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace MMEXView.Data.Transactions
{
    public partial class TransactionsGrid : UserControl
    {
        private DataSet? _dataSet;

        public TransactionsGrid()
        {
            InitializeComponent();
            txtSearch.TextChanged += txtSearch_TextChanged;
            kryptonDataGridView1.SelectionChanged += KryptonDataGridView1_SelectionChanged;

            kryptonDataGridView1.CellFormatting += KryptonDataGridView1_CellFormatting;
        }

        public void LoadDatabase(string filePath)
        {
            _dataSet = new DataSet();

            using var conn = new SQLiteConnection($"Data Source={filePath};Version=3;Read Only=True;");
            conn.Open();

            var sql = TransactionsSql.All.Replace("{CATEG_DELIMITER}", " > ");

            using var cmd = new SQLiteCommand(sql, conn);
            using var adapter = new SQLiteDataAdapter(cmd);
            //adapter.FillSchema(_dataSet, SchemaType.Source, "Transactions");
            adapter.Fill(_dataSet, "Transactions");

            kryptonDataGridView1.DataSource = _dataSet.Tables["Transactions"];

            SetupGridColumns();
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
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; // 기본은 고정
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // 2. 표시할 컬럼만 켜고, 헤더 텍스트 및 순서 지정
            for (int i = 0; i < displayColumns.Length; i++)
            {
                string colName = displayColumns[i];

                if (kryptonDataGridView1.Columns.Contains(colName))
                {
                    var col = kryptonDataGridView1.Columns[colName];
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

                    // ★ 금액 컬럼(WITHDRAWAL, DEPOSIT) 처리
                    if (colName == "WITHDRAWAL" || colName == "DEPOSIT")
                    {
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        col.Width = 100;
                    }
                    // ★ 특정 컬럼은 내용에 맞게 자동 조정
                    else if (colName == "TRANSDATE" || colName == "TRANSID" || colName == "STATUS" || colName == "LASTUPDATEDTIME" || colName == "ACCOUNTNAME" || colName =="PAYEENAME" || colName == "STATUS")
                    {
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    }
                    // ★ NOTES 컬럼만 남는 공간을 채우도록 설정
                    else if (colName == "NOTES" || colName == "GROUPSPLITNOTES")
                    {
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        col.MinimumWidth = 200; // 최소 너비 지정 (너무 작아지지 않게)
                    }
                    // 나머지 컬럼은 적절한 기본 너비 지정
                    else
                    {
                        col.Width = 100;
                    }
                }
            }

            // ★ 그리드 전체가 남는 공간을 채우도록 설정
            kryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (_dataSet == null || !_dataSet.Tables.Contains("Transactions")) return;

            var keyword = txtSearch.Text.Trim();
            var master = _dataSet.Tables["Transactions"]!;

            if (string.IsNullOrEmpty(keyword))
            {
                master.DefaultView.RowFilter = "";
                return;
            }

            var hits = master.AsEnumerable()
                .Where(r => r.ItemArray.Any(f => f?.ToString()
                    .Contains(keyword, StringComparison.OrdinalIgnoreCase) == true))
                .Select(r => r["TRANSID"]);

            var ids = hits.Distinct().ToList();
            master.DefaultView.RowFilter = ids.Any()
                ? $"TRANSID IN ({string.Join(",", ids)})"
                : "1=0";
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
            // 헤더 행은 무시
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var dgv = kryptonDataGridView1;
            string columnName = dgv.Columns[e.ColumnIndex].Name;

            var row = dgv.Rows[e.RowIndex];

            // ID 컬럼(TRANSID)에만 적용 (입금/출금/이체 배경색)
            if (columnName == "TRANSID")
            {
                if (dgv.Columns.Contains("TRANSCODE"))
                {
                    string transCode = row.Cells["TRANSCODE"].Value?.ToString() ?? "";

                    Color backColor = transCode switch
                    {
                        "Deposit"    => Color.FromArgb(200, 255, 200), // 입금 (연한 초록)
                        "Withdrawal" => Color.FromArgb(255, 200, 200), // 출금 (연한 빨강)
                        "Transfer"   => Color.FromArgb(200, 200, 255), // 이체 (연한 파랑)
                        _            => Color.White                   // 기타
                    };

                    e.CellStyle.BackColor = backColor;
                    e.CellStyle.SelectionBackColor = backColor; // 선택 시에도 색상 유지
                }
                return; // ★ ID 컬럼 처리는 여기서 끝내고, 아래 COLOR 로직을 타지 않게 함
            }

            // TRANSDATE 컬럼의 날짜 형식 지정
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

            // WITHDRAWAL, DEPOSIT 컬럼의 금액 형식 지정
            if (columnName == "WITHDRAWAL" || columnName == "DEPOSIT")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    if (decimal.TryParse(e.Value.ToString(), out decimal amount))
                    {
                        // 소수점이 있으면 그대로, 없으면 정수로 표시. 천 단위 콤마 적용.
                        e.Value = amount.ToString("#,##0.####################");
                        e.FormattingApplied = true;
                    }
                }
            }

            // COLOR 컬럼에 따라 행 색상 변경
            if (!dgv.Columns.Contains("COLOR"))
                return;

            var colorValue = row.Cells["COLOR"].Value;
            if (colorValue == null || colorValue == DBNull.Value)
                return;

            if (int.TryParse(colorValue.ToString(), out int colorId) && colorId >= 1 && colorId <= 7)
            {
                Color rowColor = Data.Options.OptionsDac.GetColorbyUserColor(colorId);
                if (rowColor != Color.Transparent)
                {
                    e.CellStyle.BackColor = rowColor;
                    e.CellStyle.SelectionBackColor = rowColor;
                }
            }

            // STATUS 컬럼이 존재하고, 값이 "R"이 아닌 경우 글씨를 굵게 표시
            if (dgv.Columns.Contains("STATUS"))
            {
                string status = row.Cells["STATUS"].Value?.ToString()?.Trim() ?? "";
                if (!string.Equals(status, "R", StringComparison.OrdinalIgnoreCase))
                {
                    var baseFont = e.CellStyle?.Font ?? row.DefaultCellStyle.Font ?? dgv.Font;
                    e.CellStyle!.Font = new Font(baseFont, baseFont.Style | FontStyle.Bold);
                }
            }
        }
    }
}