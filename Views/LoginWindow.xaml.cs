using System.Windows;
using WarehouseSystem.Data;
using WarehouseSystem.Models;

namespace WarehouseSystem.Views
{
    public partial class LoginWindow : Window
    {
        private readonly UsersRepository repo = new UsersRepository();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            var user = repo.GetByUsername(username);

            if (user == null || user.PasswordHash != password)
            {
                MessageBox.Show("用户名或密码错误！");
                return;
            }

            // 登录成功，根据角色打开不同的主界面
            if (user.Role == "管理员")
            {
                MainWindow main = new MainWindow();
                main.Show();
            }
            else if (user.Role == "员工")
            {
                ItemWindow warehouse = new ItemWindow();
                warehouse.Show();
            }

            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
