using System;
using System.Windows;
using System.Windows.Controls;
using WarehouseSystem.Data;
using WarehouseSystem.Models;

namespace WarehouseSystem.Views
{
    public partial class AddUserWindow : Window
    {
        private readonly UsersRepository repo = new UsersRepository();

        public AddUserWindow()
        {
            InitializeComponent();
            cbRole.SelectedIndex = 1; // 默认选中“员工”
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("用户名不能为空");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("密码不能为空");
                return;
            }

            string role = (cbRole.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "员工";

            var user = new User
            {
                Username = txtUsername.Text.Trim(),
                PasswordHash = txtPassword.Password, // 简化处理，建议改为哈希
                Role = role,
                CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                LastLogin = null
            };

            try
            {
                repo.Add(user);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加失败: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
