using System.Windows;
using SQLitePCL;

namespace WarehouseSystem
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // 初始化 SQLite 库，只调用一次
            Batteries.Init();

            base.OnStartup(e);
        }
    }
}
