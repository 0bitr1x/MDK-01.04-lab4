using MDK_01._04_lab4.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace MDK_01._04_lab4
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Запускаем окно входа вместо главного окна
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}
