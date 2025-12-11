using System;
using System.Windows;
using WarehouseSystem.Data;
using WarehouseSystem.Models;

namespace WarehouseSystem.Views
{
    /// <summary>
    /// AddItemWindow.xaml 的交互逻辑
    /// </summary>
    public partial class AddItemWindow : Window
    {
        private readonly ItemsRepository repo = new ItemsRepository();

        public AddItemWindow()
        {
            InitializeComponent();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("物品名称不能为空");
                return;
            }

            if (!int.TryParse(txtSupplierId.Text, out int supplierId))
            {
                MessageBox.Show("供应商ID必须是数字");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("库存必须是数字");
                return;
            }

            var item = new Item
            {
                Name = txtName.Text.Trim(),
                SKU = txtSKU.Text.Trim(),
                SupplierId = supplierId,
                Stock = stock,
                Location = txtLocation.Text.Trim(),
                UpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            try
            {
                repo.Add(item);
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
