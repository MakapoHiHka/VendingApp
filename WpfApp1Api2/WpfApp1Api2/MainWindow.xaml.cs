using System.Net.Http;
using System.Net.Http.Json; // Для удобной работы с JSON
using System.Text;
using System.Text.Json; // Встроенный сериализатор (не нужно ставить доп. пакеты)
using System.Windows;
using WpfApp1Api2.Models;

namespace WpfApp1Api2
{
    public partial class MainWindow : Window
    {
        // Статическое поле для хранения токена - будет доступно во всём приложении
        // Можно потом вынести в отдельный класс AuthService, но для начала так проще
        public static string? AccessToken { get; private set; }

        // Базовый адрес твоего API
        private const string ApiBaseUrl = "http://localhost:8080";

        // HttpClient лучше создавать один раз и переиспользовать
        // Делаем static, чтобы не создавать новый при каждом клике
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiBaseUrl)
        };

        public MainWindow()
        {
            InitializeComponent();

        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            // 1. Получаем данные из полей ввода
            string email = MailBox.Text.Trim();
            string password = PassBox.Password; 

            // 2. Простая валидация - проверяем, что поля не пустые
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните почту и пароль", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Готовим объект запроса (соответствует LoginRequest из твоего OpenAPI)
            var loginRequest = new
            {
                email = email,
                password = password
            };

            try
            {
                // 4. Отправляем POST-запрос на /auth/login
                // Using var response = ... автоматически освободит ресурсы после выполнения
                using var response = await _httpClient.PostAsJsonAsync("/auth/login", loginRequest);

                // 5. Проверяем статус ответа
                if (response.IsSuccessStatusCode)
                {
                    // 6. Читаем ответ и десериализуем в объект
                    // Соответствует AuthResponse из OpenAPI: { "accessToken": "..." }
                    var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();

                    if (authResponse?.AccessToken != null)
                    {
                        // 7. Сохраняем токен в статическое свойство
                        AccessToken = authResponse.AccessToken;

                        // 8. Сообщаем пользователю об успехе
                        MessageBox.Show("Успешный вход!", "Добро пожаловать",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        // 9. Здесь можно открыть главное окно приложения
                        // var mainWindow = new MainPage(); // или как оно у тебя называется
                        // mainWindow.Show();
                        // this.Close(); // Закрываем окно авторизации

                        // Для теста просто выведем токен (в реальном приложении так не делай!)
                        Console.WriteLine($"Токен получен: {AccessToken.Substring(0, Math.Min(20, AccessToken.Length))}...");
                    }
                    else
                    {
                        MessageBox.Show("Не удалось получить токен доступа", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Обработка ошибок от сервера (401, 400, 500 и т.д.)
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка авторизации: {response.StatusCode}\n{errorContent}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (HttpRequestException ex)
            {
                // Ошибка сети: сервер недоступен, нет интернета и т.п.
                MessageBox.Show($"Не удалось подключиться к серверу: {ex.Message}\n\n" +
                    $"Проверьте, запущен ли сервер на {ApiBaseUrl}",
                    "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                // Любые другие непредвиденные ошибки
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    // Класс для десериализации ответа от сервера
    // Соответствует схеме AuthResponse из твоего OpenAPI
    //public class AuthResponse
    //{
    //    public string AccessToken { get; set; } = string.Empty;
    //}
}