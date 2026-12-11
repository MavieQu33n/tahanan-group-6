using System;
using System.Data;
using System.Data.SqlClient;

namespace TahananCMS
{
    public static class DbHelper
    {
        private static string _connString = null;

        public static string ConnString
        {
            get
            {
                if (_connString != null) return _connString;

                string[] servers = {
                    @"localhost\SQLEXPRESS",
                    @".",
                    @"localhost",
                    @"(localdb)\MSSQLLocalDB",
                    Environment.MachineName + @"\SQLEXPRESS",
                    Environment.MachineName
                };

                foreach (string srv in servers)
                {
                    string testConn = $@"Server={srv};Database=TahananDB;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=2;";
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(testConn))
                        {
                            conn.Open();
                            _connString = $@"Server={srv};Database=TahananDB;Trusted_Connection=True;TrustServerCertificate=True;";
                            return _connString;
                        }
                    }
                    catch { }
                }

                return @"Server=localhost\SQLEXPRESS;Database=TahananDB;Trusted_Connection=True;TrustServerCertificate=True;";
            }
        }

        public static DataTable GetTable(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
