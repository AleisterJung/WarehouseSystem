using System.Windows;
using WarehouseSystem.Data;
using WarehouseSystem.Models;

namespace WarehouseSystem.Views
{
    public partial class UserManagementWindow : Window
    {
        private readonly UsersRepository repo = new UsersRepository();

        public UserManagementWindow()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            dgUsers.ItemsSource = repo.GetAll();
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            AddUserWindow win = new AddUserWindow { Owner = this };
            if (win.ShowDialog() == true)
            {
                LoadUsers();
            }
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                // 打开编辑窗口，并传入选中的用户
                EditUserWindow editWin = new EditUserWindow(selectedUser)
                {
                    Owner = this
                };

                bool? result = editWin.ShowDialog();

                if (result == true)
                {
                    // 编辑窗口保存成功后刷新用户列表
                    LoadUsers();
                    MessageBox.Show($"用户 {selectedUser.Username} 已更新！");
                }
            }
            else
            {
                MessageBox.Show("请先选择一个用户");
            }
        }


        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                repo.Delete(selectedUser.Username);
                LoadUsers();
                MessageBox.Show("用户已删除");
            }
            else
            {
                MessageBox.Show("请先选择一个用户");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }
    }
}