using MDK_01._04_lab4.Services;
using MDK_01._04_lab4.ViewModels;
using System.Windows;

namespace MDK_01._04_lab4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }

        public MainWindow(string token, string username, string serverUrl)
        {
            InitializeComponent();
            
            // Инициализация ViewModel с зависимостями
            var apiService = new ApiService(serverUrl)
            {
                Token = token
            };
            ViewModel = new MainViewModel(apiService)
            {
                IsLoggedIn = true,
                IsConnected = true,
                StatusMessage = $"Вход выполнен: {username}"
            };
            DataContext = ViewModel;
            
            // Автоматически загружаем данные после входа
            _ = ViewModel.LoadMedicinesAsync();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            // Закрываем приложение
            Application.Current.Shutdown();
        }
    }
}