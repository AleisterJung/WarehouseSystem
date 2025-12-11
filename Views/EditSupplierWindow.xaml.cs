using System;
using System.Windows;
using WarehouseSystem.Data;
using WarehouseSystem.Models;

namespace WarehouseSystem.Views
{
    /// <summary>
    /// EditSupplierWindow.xaml 的交互逻辑
    /// </summary>
    public partial class EditSupplierWindow : Window
    {
        private readonly SuppliersRepository repo = new SuppliersRepository();
        private readonly Supplier _supplier;

        // 构造函数，传入要编辑的供应商对象
        public EditSupplierWindow(Supplier supplier)
        {
            InitializeComponent();
            _supplier = supplier;

            // 初始化控件
            txtName.Text = supplier.Name;
            txtContact.Text = supplier.Contact;
            txtAddress.Text = supplier.Address;
        }

        // 保存按钮
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("供应商名称不能为空");
                return;
            }

            _supplier.Name = txtName.Text.Trim();
            _supplier.Contact = txtContact.Text.Trim();
            _supplier.Address = txtAddress.Text.Trim();

            try
            {
                repo.Update(_supplier);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新失败: {ex.Message}");
            }
        }

        // 取消按钮
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
