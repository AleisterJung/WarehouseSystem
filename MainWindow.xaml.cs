using System.Windows;
using WarehouseSystem.Views;

namespace WarehouseSystem
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // 用户管理
        private void UserManagementV(object sender, RoutedEventArgs e)
        {
            UserManagementWindow win = new UserManagementWindow
            {
                Owner = this
            };

            bool? result = win.ShowDialog();
            if (result == true)
            {
                MessageBox.Show("用户操作完成！");
            }
        }

        // 供应商管理
        // 供应商管理
        private void SupplierManagementV(object sender, RoutedEventArgs e)
        {
            SupplierWindow win = new SupplierWindow
            {
                Owner = this
            };

            win.ShowDialog();
        }

        // 仓库管理
        private void WarehouseManagementV(object sender, RoutedEventArgs e)
        {
            ItemWindow win = new ItemWindow
            {
                Owner = this
            };

            win.ShowDialog();
        }

    }
}
