using System;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using WpfApp1Api2.Models;
using WpfApp1Api2.Services;

namespace WpfApp1Api2.Pages
{
    public partial class MonitorPage : UserControl
    {
        private readonly ApiService _apiService;
        private List<VendingMachine.VendingMachineResponse> _allVendingMachines;
        private readonly Random _random;

        public MonitorPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            _apiService.SetAuthToken(App.AccessToken);
            _allVendingMachines = new List<VendingMachine.VendingMachineResponse>();
            _random = new Random(Guid.NewGuid().GetHashCode()); // ✅ Правильная инициализация Random

            Loaded += MonitorPage_Loaded;
        }

        private async void MonitorPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadVendingMachines();
        }

        private async System.Threading.Tasks.Task LoadVendingMachines()
        {
            try
            {
                var machines = await _apiService.GetAllVendingMachines();
                _allVendingMachines = machines ?? new List<VendingMachine.VendingMachineResponse>();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MonitorPage] Error: {ex}");

                // ✅ Даже при ошибке показываем пустую таблицу, а не крашим приложение
                _allVendingMachines = new List<VendingMachine.VendingMachineResponse>();
                ApplyFilters();

                NotificationService.Instance.Show(
                    "Ошибка",
                    "Не удалось загрузить данные монитора",
                    Services.NotificationType.Critical);
            }
        }

        private void ApplyFilters_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            try
            {
                var filtered = _allVendingMachines?.AsEnumerable() ?? Enumerable.Empty<VendingMachine.VendingMachineResponse>();

                // 🔹 Фильтр по состоянию
                if (StatusFilter?.SelectedItem is ComboBoxItem statusItem)
                {
                    string status = statusItem.Content?.ToString();
                    filtered = status switch
                    {
                        "Работает (Зеленый)" => filtered.Where(vm => vm?.Status == "WORKING"),
                        "Не работает (Красный)" => filtered.Where(vm => vm?.Status == "BROKEN"),
                        "На обслуживании (Синий)" => filtered.Where(vm => vm?.Status == "UNDER_MAINTENANCE"),
                        _ => filtered
                    };
                }

                // 🔹 Фильтр по типу подключения
                if (TypeFilter?.SelectedItem is ComboBoxItem typeItem)
                {
                    string type = typeItem.Content?.ToString();
                    filtered = type switch
                    {
                        "CARD (Карта)" => filtered.Where(vm => vm?.Type == "CARD"),
                        "CASH (Наличные)" => filtered.Where(vm => vm?.Type == "CASH"),
                        "BOTH (Оба)" => filtered.Where(vm => vm?.Type == "BOTH"),
                        _ => filtered
                    };
                }

                // 🔹 Дополнительные фильтры (эмуляция)
                // Можно расширить при необходимости

                var result = filtered.ToList();

                // ✅ Безопасная установка ItemsSource
                MonitorGrid.ItemsSource = result;

                // ✅ Обновляем итоговую информацию
                TotalMachinesText.Text = result.Count.ToString();

                // Генерируем случайные суммы денег для эмуляции
                decimal totalMoney = result
                    .Where(vm => vm != null)
                    .Sum(vm => (decimal)(_random.Next(1000, 10000) + _random.NextDouble() * 100));
                TotalMoneyText.Text = $"{totalMoney:F2} ₽";

                if (result.Count == 0 && _allVendingMachines.Count > 0)
                {
                    NotificationService.Instance.Show(
                        "Нет результатов",
                        "По заданным фильтрам автоматы не найдены",
                        Services.NotificationType.Information);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MonitorPage.ApplyFilters] Error: {ex}");
                MonitorGrid.ItemsSource = new List<VendingMachine.VendingMachineResponse>();
            }
        }
    }
}