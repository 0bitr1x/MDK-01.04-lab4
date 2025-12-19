using MDK_01._04_lab4.Services;
using MDK_01._04_lab4.ViewModels;
using System.Windows;

namespace MDK_01._04_lab4.Views
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginViewModel ViewModel { get; }

        public LoginWindow()
        {
            InitializeComponent();
            
            var apiService = new ApiService();
            ViewModel = new LoginViewModel(apiService);
            DataContext = ViewModel;
            
            // Подписываемся на событие успешного входа
            ViewModel.LoginSuccess += ViewModel_LoginSuccess;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.PasswordBox passwordBox && ViewModel != null)
            {
                ViewModel.Password = passwordBox.Password;
            }
        }

        private void ViewModel_LoginSuccess(object? sender, LoginSuccessEventArgs e)
        {
            // Закрываем окно входа и открываем главное окно
            var mainWindow = new MainWindow(e.Token, e.Username, e.ServerUrl);
            mainWindow.Show();
            this.Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}

