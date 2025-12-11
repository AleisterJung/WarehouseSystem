using System;
using System.Windows;
using WarehouseSystem.Data;
using WarehouseSystem.Models;

namespace WarehouseSystem.Views
{
    public partial class SupplierWindow : Window
    {
        private readonly SuppliersRepository repo = new SuppliersRepository();

        public SupplierWindow()
        {
            InitializeComponent();
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            dgSuppliers.ItemsSource = repo.GetAll();
        }

        // 添加供应商
        private void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            AddSupplierWindow win = new AddSupplierWindow
            {
                Owner = this
            };

            bool? result = win.ShowDialog();
            if (result == true)
            {
                LoadSuppliers();
                MessageBox.Show("供应商添加成功！");
            }
        }

        // 编辑供应商
        private void EditSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is Supplier selectedSupplier)
            {
                EditSupplierWindow win = new EditSupplierWindow(selectedSupplier)
                {
                    Owner = this
                };

                bool? result = win.ShowDialog();
                if (result == true)
                {
                    LoadSuppliers();
                    MessageBox.Show("供应商信息已更新！");
                }
            }
            else
            {
                MessageBox.Show("请先选择一个供应商");
            }
        }

        // 删除供应商
        private void DeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is Supplier selectedSupplier)
            {
                repo.Delete(selectedSupplier.Id);
                LoadSuppliers();
                MessageBox.Show("供应商已删除！");
            }
            else
            {
                MessageBox.Show("请先选择一个供应商");
            }
        }

        // 刷新
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSuppliers();
        }
    }
}
