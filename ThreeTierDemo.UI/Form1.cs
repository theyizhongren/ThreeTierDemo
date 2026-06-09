using System;
using System.Windows.Forms;
using ThreeTierDemo.BLL;
using ThreeTierDemo.Model;

namespace ThreeTierDemo.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = textBox1.Text.Trim();
                string pwd = textBox2.Text.Trim();

                // 仅调用BLL层
                UserBLL userBll = new UserBLL();
                User loginUser = userBll.Login(name, pwd);

                MessageBox.Show($"登录成功！欢迎你：{loginUser.NickName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("登录失败：" + ex.Message);
            }
        }
    }
}