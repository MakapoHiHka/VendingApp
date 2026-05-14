using System.Windows;

namespace WpfApp1Api2
{
    public partial class App : Application
    {
        // Статическое свойство для хранения токена авторизации
        public static string? AccessToken { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Глобальная обработка необработанных исключений
            DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            // Логирование ошибки
            System.IO.File.AppendAllText("error.log",
                $"[{System.DateTime.Now}] {e.Exception.Message}\n{e.Exception.StackTrace}\n\n");

            MessageBox.Show(
                $"Произошла непредвиденная ошибка:\n\n{e.Exception.Message}\n\n" +
                "Ошибка была записана в файл error.log",
                "Ошибка приложения",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }
    }
}