using System;
using System.Data;
using System.Data.SqlClient;

namespace ThreeTierDemo.Common
{
    public static class DBHelper
    {
        // 数据库连接字符串，修改为你自己的库信息
        private static readonly string ConnStr = "Server=localhost\\SQLEXPRESS;Database=TestDB;Uid=sa;Pwd=1234;";

        /// <summary>
        /// 获取数据库连接对象
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnStr);
        }

        /// <summary>
        /// 执行增删改，返回受影响行数
        /// </summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] paras)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (paras != null && paras.Length > 0)
                        cmd.Parameters.AddRange(paras);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 执行查询，返回DataTable
        /// </summary>
        public static DataTable GetDataTable(string sql, params SqlParameter[] paras)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (paras != null && paras.Length > 0)
                        cmd.Parameters.AddRange(paras);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    return dt;
                }
            }
        }
    }
}