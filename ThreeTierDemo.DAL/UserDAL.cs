using System;
using System.Data;
using System.Data.SqlClient;
using ThreeTierDemo.Common;
using ThreeTierDemo.Model;

namespace ThreeTierDemo.DAL
{
    public class UserDAL
    {
        /// <summary>
        /// 根据用户名查询用户
        /// </summary>
        public User GetUserByName(string userName)
        {
            string sql = "SELECT * FROM [User] WHERE UserName=@UserName";
            SqlParameter para = new SqlParameter("@UserName", userName);
            DataTable dt = DBHelper.GetDataTable(sql, para);

            if (dt.Rows.Count <= 0)
                return null;

            // 数据行转实体
            User user = new User();
            user.Id = Convert.ToInt32(dt.Rows[0]["Id"]);
            user.UserName = dt.Rows[0]["UserName"].ToString();
            user.Password = dt.Rows[0]["Password"].ToString();
            user.NickName = dt.Rows[0]["NickName"].ToString();
            return user;
        }
    }
}