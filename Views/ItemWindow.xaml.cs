using System;
using System.Windows;
using WarehouseSystem.Data;
using WarehouseSystem.Models;

namespace WarehouseSystem.Views
{
    public partial class ItemWindow : Window
    {
        private readonly ItemsRepository repo = new ItemsRepository();

        public ItemWindow()
        {
            InitializeComponent();
            LoadItems();
        }

        private void LoadItems()
        {
            dgItems.ItemsSource = repo.GetAll();
        }

        // 添加物品
        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            AddItemWindow win = new AddItemWindow
            {
                Owner = this
            };

            bool? result = win.ShowDialog();
            if (result == true)
            {
                LoadItems();
                MessageBox.Show("物品添加成功！");
            }
        }

        // 编辑物品
        private void EditItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgItems.SelectedItem is Item selectedItem)
            {
                EditItemWindow win = new EditItemWindow(selectedItem)
                {
                    Owner = this
                };

                bool? result = win.ShowDialog();
                if (result == true)
                {
                    LoadItems();
                    MessageBox.Show("物品信息已更新！");
                }
            }
            else
            {
                MessageBox.Show("请先选择一个物品");
            }
        }

        // 删除物品
        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgItems.SelectedItem is Item selectedItem)
            {
                repo.Delete(selectedItem.Id);
                LoadItems();
                MessageBox.Show("物品已删除！");
            }
            else
            {
                MessageBox.Show("请先选择一个物品");
            }
        }

        // 刷新
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadItems();
        }
    }
}
