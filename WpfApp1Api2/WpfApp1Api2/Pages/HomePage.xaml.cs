using System.Windows.Controls;
using WpfApp1Api2.Services;

namespace WpfApp1Api2.Pages
{
    public partial class HomePage : UserControl
    {
        private readonly ApiService _apiService;

        public HomePage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            _apiService.SetAuthToken(App.AccessToken);

            Loaded += HomePage_Loaded;
        }

        private async void HomePage_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            await LoadDashboardData();
        }

        private async System.Threading.Tasks.Task LoadDashboardData()
        {
            try
            {
                // Загружаем данные
                var vendingMachines = await _apiService.GetAllVendingMachines();

                if (vendingMachines != null)
                {
                    int total = vendingMachines.Count;
                    int working = vendingMachines.Count(vm => vm.Status == "WORKING");
                    int broken = vendingMachines.Count(vm => vm.Status == "BROKEN");
                    int maintenance = vendingMachines.Count(vm => vm.Status == "UNDER_MAINTENANCE");

                    // Эффективность
                    double efficiency = total > 0 ? (double)working / total * 100 : 0;
                    EfficiencyText.Text = $"{efficiency:F1}%";

                    // Состояние
                    WorkingCount.Text = working.ToString();
                    BrokenCount.Text = broken.ToString();
                    MaintenanceCount.Text = maintenance.ToString();

                    // Показываем уведомление если есть сломанные
                    if (broken > 0)
                    {
                        NotificationService.Instance.Show(
                            "Внимание",
                            $"{broken} автомат(ов) не работает",
                            Services.NotificationType.Warning);
                    }
                }
            }
            catch (System.Exception ex)
            {
                NotificationService.Instance.Show(
                    "Ошибка",
                    "Не удалось загрузить данные",
                    Services.NotificationType.Critical);
            }
        }
    }
}