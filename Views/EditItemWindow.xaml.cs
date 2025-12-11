using System;
using System.Windows;
using WarehouseSystem.Data;
using WarehouseSystem.Models;

namespace WarehouseSystem.Views
{
    public partial class EditItemWindow : Window
    {
        private readonly ItemsRepository repo = new ItemsRepository();
        private readonly Item _item;

        public EditItemWindow(Item item)
        {
            InitializeComponent();
            _item = item;

            // 初始化控件
            txtName.Text = item.Name;
            txtSKU.Text = item.SKU;
            txtSupplierId.Text = item.SupplierId.ToString();
            txtStock.Text = item.Stock.ToString();
            txtLocation.Text = item.Location;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _item.Name = txtName.Text.Trim();
                _item.SKU = txtSKU.Text.Trim();
                _item.SupplierId = int.TryParse(txtSupplierId.Text, out int sid) ? sid : 0;
                _item.Stock = int.TryParse(txtStock.Text, out int stock) ? stock : 0;
                _item.Location = txtLocation.Text.Trim();
                _item.UpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                repo.Update(_item);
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
