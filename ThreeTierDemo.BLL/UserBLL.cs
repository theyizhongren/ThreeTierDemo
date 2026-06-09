using System;
using ThreeTierDemo.DAL;
using ThreeTierDemo.Model;

namespace ThreeTierDemo.BLL
{
    public class UserBLL
    {
        // 实例化DAL对象
        private readonly UserDAL userDal = new UserDAL();

        /// <summary>
        /// 登录业务逻辑
        /// </summary>
        public User Login(string userName, string pwd)
        {
            // 1. 基础业务校验
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(pwd))
                throw new Exception("用户名和密码不能为空");

            // 2. 调用DAL查询数据
            User user = userDal.GetUserByName(userName);

            // 3. 业务判断
            if (user == null)
                throw new Exception("用户名不存在");
            if (user.Password != pwd)
                throw new Exception("密码错误");

            return user;
        }
    }
}