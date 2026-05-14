using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp1Api2.Models;
using WpfApp1Api2.Pages;
using WpfApp1Api2.Services;

namespace WpfApp1Api2.Windows
{
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService;
        private User.UserResponse? _currentUser;
        private bool _isSidebarExpanded = true;

        public MainWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
            _apiService.SetAuthToken(App.AccessToken);

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadUserProfile();
            ShowPage("Home");
        }

        private async System.Threading.Tasks.Task LoadUserProfile()
        {
            // ВРЕМЕННО: эмуляция данных
            _currentUser = new User.UserResponse
            {
                Id = 1,
                FullName = "Иванов Иван Иванович",
                Email = "ivanov@franchise.ru",
                Role = "ADMIN",
                Phone = "+7 (999) 123-45-67"
            };

            ProfileName.Text = _currentUser.FullName;
            ProfileRole.Text = _currentUser.Role == "ADMIN" ? "Администратор" : "Оператор";
        }

        private void ProfileToggle_Click(object sender, MouseButtonEventArgs e)
        {
            ProfileDropdown.Visibility = ProfileDropdown.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void ViewProfile_Click(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show($"Профиль: {_currentUser?.FullName}\n" +
                          $"Email: {_currentUser?.Email}\n" +
                          $"Телефон: {_currentUser?.Phone}\n" +
                          $"Роль: {(_currentUser?.Role == "ADMIN" ? "Администратор" : "Оператор")}",
                "Мой профиль", MessageBoxButton.OK, MessageBoxImage.Information);
            ProfileDropdown.Visibility = Visibility.Collapsed;
        }

        private void Logout_Click(object sender, MouseButtonEventArgs e)
        {
            App.AccessToken = null;
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string pageTag)
            {
                ShowPage(pageTag);
            }
        }

        private void ShowPage(string pageName)
        {
            // Сброс выделения
            BtnHome.Background = Brushes.Transparent;

            switch (pageName)
            {
                case "Home":
                    PageTitle.Text = "Главная";
                    MainContent.Content = new HomePage();
                    BtnHome.Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(52, 152, 219));
                    break;
                case "Monitor":
                    PageTitle.Text = "Монитор торговых автоматов";
                    MainContent.Content = new MonitorPage();
                    break;
                case "Admin":
                    PageTitle.Text = "Администрирование торговых автоматов";
                    MainContent.Content = new AdminPage();
                    break;
            }
        }

        private void ToggleSidebar_Click(object sender, RoutedEventArgs e)
        {
            if (_isSidebarExpanded)
            {
                SidebarColumn.Width = new GridLength(60);
                // Скрываем текст кнопок (можно добавить через VisualStateManager)
            }
            else
            {
                SidebarColumn.Width = new GridLength(220);
            }
            _isSidebarExpanded = !_isSidebarExpanded;
        }
    }
}