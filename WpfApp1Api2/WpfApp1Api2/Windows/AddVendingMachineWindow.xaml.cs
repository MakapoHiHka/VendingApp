using System;
using System.Windows;
using System.Windows.Input;
using WpfApp1Api2.Models;
using WpfApp1Api2.Services;
using static WpfApp1Api2.Models.VendingMachine;

namespace WpfApp1Api2.Windows
{
    public partial class AddVendingMachineWindow : Window
    {
        private readonly ApiService _apiService;

        // Флаг успешного создания (для обновления таблицы в AdminPage)
        public bool Success { get; private set; }

        public AddVendingMachineWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
            _apiService.SetAuthToken(App.AccessToken);

            InitializeDropdowns();
            SetDefaultDates();
        }

        private void InitializeDropdowns()
        {
            TypeBox.ItemsSource = new[] { "CARD", "CASH", "BOTH" };
            TypeBox.SelectedItem = "BOTH";

            StatusBox.ItemsSource = new[] { "WORKING", "BROKEN", "UNDER_MAINTENANCE" };
            StatusBox.SelectedItem = "WORKING";

            CountryBox.ItemsSource = new[] { "RU", "CN", "US", "DE", "JP", "KR", "OTHER" };
            CountryBox.SelectedItem = "RU";
        }

        private void SetDefaultDates()
        {
            // Устанавливаем разумные значения по умолчанию
            ManufacturePicker.SelectedDate = DateTime.Today.AddYears(-2);
            CommissionPicker.SelectedDate = DateTime.Today;
            InventoryPicker.SelectedDate = DateTime.Today;
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. Сбрасываем предыдущие подсветки ошибок
            ClearAllHighlights();

            // 2. Собираем данные из формы
            var request = CollectFormData();

            // 3. Запускаем валидацию
            var validationErrors = ValidationService.ValidateVendingMachine(request);

            // 4. Если есть ошибки — показываем их и подсвечиваем поля
            if (validationErrors.Any())
            {
                ShowValidationErrors(validationErrors, request);
                return;
            }

            // 5. Всё ок — отправляем запрос на сервер
            try
            {
                IsEnabled = false;
                Cursor = Cursors.Wait;

                var response = await _apiService.CreateVendingMachineAsync(request);

                if (response != null && response.Id > 0)
                {
                    Success = true;
                    NotificationService.Instance.Show(
                        "Успешно",
                        $"Автомат '{request.Location}' добавлен в сеть",
                        Services.NotificationType.Information);
                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Сервер вернул ошибку при создании автомата. " +
                        "Возможно, нарушены уникальные ограничения (серийный/инвентарный номер).",
                        "Ошибка API",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось подключиться к серверу:\n{ex.Message}",
                    "Ошибка сети",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                IsEnabled = true;
                Cursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// Собирает данные из формы в объект запроса
        /// </summary>
        private VendingMachine.VendingMachineRequest CollectFormData()
        {
            return new VendingMachine.VendingMachineRequest
            {
                Location = LocationBox.Text.Trim(),
                Model = ModelBox.Text.Trim(),
                Manufacturer = ManufacturerBox.Text.Trim(),
                SerialNumber = SerialNumberBox.Text.Trim(),
                InventoryNumber = InventoryNumberBox.Text.Trim(),
                Type = TypeBox.SelectedItem?.ToString()?.ToUpper() ?? "BOTH",
                Status = StatusBox.SelectedItem?.ToString()?.ToUpper() ?? "WORKING",
                CountryOfOrigin = CountryBox.SelectedItem?.ToString()?.ToUpper() ?? "RU",

                TotalIncome = 0, // По умолчанию 0, можно добавить поле в форму при необходимости
                ResourceHours = long.TryParse(ResourceHoursBox.Text, out var rh) ? rh : 0,
                VerificationIntervalMonths = int.TryParse(VerifIntervalBox.Text, out var vi) ? vi : 12,
                MaintenanceDurationHours = int.TryParse(MaintDurationBox.Text, out var md) ? md : 2,
                LastVerifiedByEmployee = EmployeeBox.Text.Trim(),

                ManufactureDate = ManufacturePicker.SelectedDate ?? DateTime.Today,
                CommissioningDate = CommissionPicker.SelectedDate ?? DateTime.Today,
                InventoryDate = InventoryPicker.SelectedDate ?? DateTime.Today,
                LastVerificationDate = LastVerifPicker.SelectedDate,
                NextMaintenanceDate = NextMaintPicker.SelectedDate
            };
        }

        /// <summary>
        /// Показывает ошибки валидации и подсвечивает проблемные поля
        /// </summary>
        private void ShowValidationErrors(List<string> errors, VendingMachine.VendingMachineRequest request)
        {
            var errorMessages = string.Join("\n• ", errors);
            MessageBox.Show(
                $"Исправьте ошибки в форме:\n\n• {errorMessages}",
                "Ошибка валидации",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            // Подсвечиваем поля с ошибками (простая логика, можно расширить)
            if (string.IsNullOrWhiteSpace(request.Location)) ValidationService.HighlightError(LocationBox);
            if (string.IsNullOrWhiteSpace(request.Model)) ValidationService.HighlightError(ModelBox);
            if (string.IsNullOrWhiteSpace(request.SerialNumber)) ValidationService.HighlightError(SerialNumberBox);
            if (string.IsNullOrWhiteSpace(request.InventoryNumber)) ValidationService.HighlightError(InventoryNumberBox);
            if (string.IsNullOrWhiteSpace(request.Manufacturer)) ValidationService.HighlightError(ManufacturerBox);
            if (string.IsNullOrWhiteSpace(request.LastVerifiedByEmployee)) ValidationService.HighlightError(EmployeeBox);

            if (request.ResourceHours <= 0) ValidationService.HighlightError(ResourceHoursBox);
            if (request.VerificationIntervalMonths < 1) ValidationService.HighlightError(VerifIntervalBox);
            if (request.MaintenanceDurationHours is < 1 or > 20) ValidationService.HighlightError(MaintDurationBox);

            var today = DateTime.Today;
            if (request.ManufactureDate.Date > today) ValidationService.HighlightError(ManufacturePicker);
            if (request.CommissioningDate.Date is var cd && (cd < request.ManufactureDate.Date || cd > today))
                ValidationService.HighlightError(CommissionPicker);
            if (request.InventoryDate.Date is var id && (id < request.ManufactureDate.Date || id > today))
                ValidationService.HighlightError(InventoryPicker);
        }

        /// <summary>
        /// Убирает подсветку со всех полей
        /// </summary>
        private void ClearAllHighlights()
        {
            ValidationService.ClearHighlight(LocationBox);
            ValidationService.ClearHighlight(ModelBox);
            ValidationService.ClearHighlight(SerialNumberBox);
            ValidationService.ClearHighlight(InventoryNumberBox);
            ValidationService.ClearHighlight(ManufacturerBox);
            ValidationService.ClearHighlight(EmployeeBox);
            ValidationService.ClearHighlight(ResourceHoursBox);
            ValidationService.ClearHighlight(VerifIntervalBox);
            ValidationService.ClearHighlight(MaintDurationBox);
            ValidationService.ClearHighlight(ManufacturePicker);
            ValidationService.ClearHighlight(CommissionPicker);
            ValidationService.ClearHighlight(InventoryPicker);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}