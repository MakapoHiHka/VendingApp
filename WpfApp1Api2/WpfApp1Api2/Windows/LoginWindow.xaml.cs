using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfApp1Api2.Models;
using WpfApp1Api2.Services;

namespace WpfApp1Api2.Windows
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;
        private readonly ApiService _apiService;

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
            _apiService = new ApiService();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Показываем индикатор загрузки (опционально)
            IsEnabled = false;

            try
            {
                var response = await _authService.LoginAsync(email, password);

                if (response != null && !string.IsNullOrEmpty(response.AccessToken))
                {
                    // Сохраняем токен
                    App.AccessToken = response.AccessToken;

                    // Устанавливаем токен в API сервис
                    _apiService.SetAuthToken(response.AccessToken);

                    // Открываем главное окно
                    var mainWindow = new MainWindow();
                    mainWindow.Show();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный email или пароль", "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к серверу: {ex.Message}\n\n" +
                    $"Проверьте, запущен ли сервер на http://localhost:8080",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsEnabled = true;
            }
        }

        private void RegisterText_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            // TODO: Реализовать окно регистрации
            MessageBox.Show("Регистрация будет доступна позже", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}