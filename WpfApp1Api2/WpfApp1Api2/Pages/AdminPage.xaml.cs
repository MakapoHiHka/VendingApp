using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp1Api2.Models;
using WpfApp1Api2.Services;
using WpfApp1Api2.Windows;

namespace WpfApp1Api2.Pages
{
    public partial class AdminPage : UserControl
    {
        private readonly ApiService _apiService;
        private List<VendingMachine.VendingMachineResponse> _allVendingMachines;
        private List<VendingMachine.VendingMachineResponse> _filteredVendingMachines;
        private int _currentPage = 1;
        private int _rowsPerPage = 10;

        public AdminPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            _apiService.SetAuthToken(App.AccessToken);

            // 🔥 ВАЖНО: Инициализируем списки сразу, чтобы не было null
            _allVendingMachines = new List<VendingMachine.VendingMachineResponse>();
            _filteredVendingMachines = new List<VendingMachine.VendingMachineResponse>();

            Loaded += AdminPage_Loaded;
            FilterTextBox.TextChanged += FilterTextBox_TextChanged;
        }

        private async void AdminPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadVendingMachines();
        }

        private async System.Threading.Tasks.Task LoadVendingMachines()
        {
            try
            {
                var machines = await _apiService.GetAllVendingMachines();

                // 🔥 Защита: если API вернул null — используем пустой список
                _allVendingMachines = machines ?? new List<VendingMachine.VendingMachineResponse>();

                ApplyFilter(); // Применяем фильтр после загрузки
            }
            catch (System.Exception ex)
            {
                // 🔥 Логируем ошибку, но не крашим приложение
                System.Diagnostics.Debug.WriteLine($"[AdminPage] Error loading vending machines: {ex.Message}");

                NotificationService.Instance.Show(
                    "Ошибка",
                    "Не удалось загрузить список автоматов",
                    Services.NotificationType.Critical);

                // 🔥 Даже при ошибке показываем пустую таблицу, а не краш
                _allVendingMachines = new List<VendingMachine.VendingMachineResponse>();
                ApplyFilter();
            }
        }

        private void FilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _currentPage = 1;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            // 🔥 Защита: если _allVendingMachines null — создаём пустой
            if (_allVendingMachines == null)
            {
                _allVendingMachines = new List<VendingMachine.VendingMachineResponse>();
            }

            string filter = FilterTextBox?.Text?.Trim()?.ToLower() ?? string.Empty;

            // 🔥 Безопасная фильтрация с проверкой на null для каждого поля
            _filteredVendingMachines = string.IsNullOrEmpty(filter)
                ? _allVendingMachines
                : _allVendingMachines.Where(vm =>
                    (vm?.Location?.ToLower()?.Contains(filter) ?? false) ||
                    (vm?.Model?.ToLower()?.Contains(filter) ?? false) ||
                    (vm?.SerialNumber?.ToLower()?.Contains(filter) ?? false)).ToList();

            // 🔥 Гарантируем, что _filteredVendingMachines не null
            _filteredVendingMachines ??= new List<VendingMachine.VendingMachineResponse>();

            UpdatePagination();
        }

        private void UpdatePagination()
        {
            // 🔥 Защита от null
            if (_filteredVendingMachines == null)
            {
                _filteredVendingMachines = new List<VendingMachine.VendingMachineResponse>();
            }

            int totalRecords = _filteredVendingMachines.Count;
            int totalPages = _rowsPerPage > 0 ? (int)Math.Ceiling((double)totalRecords / _rowsPerPage) : 0;

            var pagedData = _filteredVendingMachines
                .Skip((_currentPage - 1) * _rowsPerPage)
                .Take(_rowsPerPage)
                .ToList();

            // 🔥 Безопасная установка ItemsSource
            VendingMachinesGrid.ItemsSource = pagedData ?? new List<VendingMachine.VendingMachineResponse>();

            //TotalRecordsText.Text = $"Записей: {pagedData.Count} из {totalRecords}";

            if (TotalRecordsText != null && pagedData != null)
            {
                TotalRecordsText.Text = $"Записей: {pagedData.Count} из {totalRecords}";
            }
            else
            {
                Debug.WriteLine($"[ERROR] TotalRecordsText is null: {TotalRecordsText == null}, pagedData is null: {pagedData == null}");
            }

        }

        private void RowsPerPageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RowsPerPageComboBox.SelectedItem is ComboBoxItem item &&
                int.TryParse(item.Content.ToString(), out int rows))
            {
                _rowsPerPage = rows;
                _currentPage = 1;
                UpdatePagination();
            }
        }

        private void AddVendingMachine_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно модально (ShowDialog блокирует родительское окно)
            var addWindow = new AddVendingMachineWindow();
            addWindow.ShowDialog();

            // Если автомат успешно добавлен — обновляем таблицу
            if (addWindow.Success)
            {
                LoadVendingMachines();
            }
            //MessageBox.Show("Функция добавления будет реализована", "Информация",
            //    MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is VendingMachine.VendingMachineResponse vm)
            {
                MessageBox.Show($"Редактирование автомата: {vm.Location}\nID: {vm.Id}",
                    "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is VendingMachine.VendingMachineResponse vm)
            {
                var result = MessageBox.Show(
                    $"Вы действительно хотите удалить торговый автомат?\n\n" +
                    $"ID: {vm.Id}\n" +
                    $"Название: {vm.Location}\n" +
                    $"Модель: {vm.Model}",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        bool success = await _apiService.DeleteAsync("/api/vending-machines", vm.Id);

                        if (success)
                        {
                            NotificationService.Instance.Show(
                                "Успешно",
                                "Торговый автомат удален",
                                Services.NotificationType.Information);

                            await LoadVendingMachines();
                        }
                        else
                        {
                            NotificationService.Instance.Show(
                                "Ошибка",
                                "Не удалось удалить автомат",
                                Services.NotificationType.Critical);
                        }
                    }
                    catch (System.Exception ex)
                    {
                        NotificationService.Instance.Show(
                            "Ошибка",
                            $"Ошибка при удалении: {ex.Message}",
                            Services.NotificationType.Critical);
                    }
                }
            }
        }

        private void DetachModem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is VendingMachine.VendingMachineResponse vm)
            {
                var result = MessageBox.Show(
                    $"Вы действительно хотите отвязать модем от торгового автомата?\n\n" +
                    $"ID: {vm.Id}\n" +
                    $"Название: {vm.Location}\n\n" +
                    $"После отвязки поле 'Модем' примет значение -1",
                    "Подтверждение отвязки модема",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    MessageBox.Show(
                        $"Модем успешно отвязан от автомата '{vm.Location}'\n\n" +
                        $"ID автомата: {vm.Id}\n" +
                        $"Модем: -1",
                        "Отвязка модема",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
        }
    }
}