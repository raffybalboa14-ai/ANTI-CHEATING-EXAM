using System.Data;
using System.Data.OleDb;

namespace AntiCheatExamSystem
{
    public static class DataAccess
    {
        public static readonly string ConnStr =
        @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\My PC\source\repos\ANTI CHEATING EXAM\AntiCheatDB1.accdb";

        public static object ExecuteScalar(string sql, params OleDbParameter[] parameters)
        {
            using (var con = new OleDbConnection(ConnStr))
            {
                con.Open();
                using (var cmd = new OleDbCommand(sql, con))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteScalar();
                }
            }
        }

        public static DataTable ExecuteSelect(string sql, params OleDbParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (var con = new OleDbConnection(ConnStr))
            {
                con.Open();
                using (var cmd = new OleDbCommand(sql, con))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (var da = new OleDbDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public static int ExecuteNonQuery(string sql, params OleDbParameter[] parameters)
        {
            using (var con = new OleDbConnection(ConnStr))
            {
                con.Open();
                using (var cmd = new OleDbCommand(sql, con))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
