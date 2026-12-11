using System;
using System.Data;
using System.Data.SQLite;

namespace MMEXView.Data
{
    internal class SqliteHelper
    {
        public static string connection { get; set; }
        public SqliteHelper(string cs)
        {
            connection = cs;
        }
        public static DataTable DataAdapterSelectCommand(string cmdSqlstr, CommandType cmdType = CommandType.Text)
        {
            DataTable table = null;

            using (SQLiteConnection conn = new SQLiteConnection(connection))
            {
                conn.Open();

                using (SQLiteCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = cmdSqlstr;
                    cmd.Parameters.Clear();
                    cmd.CommandTimeout = 30;

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                    {
                        table = new DataTable();
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        public static DataTable DataAdapterSelectCommand(string cmdSqlstr, SQLiteParameter[] @params, CommandType cmdType = CommandType.Text)
        {
            DataTable table = null;

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connection))
                {
                    conn.Open();

                    using (SQLiteCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = cmdType;
                        cmd.CommandText = cmdSqlstr;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddRange(@params);
                        cmd.CommandTimeout = 30;

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                        {
                            table = new DataTable();
                            adapter.Fill(table);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\n{ex.StackTrace}", "DataAdapterSelectCommand");
            }
            return table;
        }
    }
}
