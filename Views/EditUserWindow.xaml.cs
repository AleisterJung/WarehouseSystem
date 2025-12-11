using System;
using System.Windows;
using System.Windows.Controls;
using WarehouseSystem.Data;
using WarehouseSystem.Models;

namespace WarehouseSystem.Views
{
    public partial class EditUserWindow : Window
    {
        private readonly UsersRepository repo = new UsersRepository();
        private readonly User _user;

        public EditUserWindow(User user)
        {
            InitializeComponent();
            _user = user;

            // 初始化控件
            txtUsername.Text = user.Username;
            txtPassword.Password = user.PasswordHash;
            cbRole.SelectedItem = user.Role == "管理员" ? cbRole.Items[0] : cbRole.Items[1];
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("密码不能为空");
                return;
            }

            string role = (cbRole.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "员工";

            _user.PasswordHash = txtPassword.Password;
            _user.Role = role;
            _user.LastLogin = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            try
            {
                repo.Update(_user);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新失败: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
