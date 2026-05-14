using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace WpfApp1Api2.Services
{
    public enum NotificationType
    {
        Critical,    // Красный
        Warning,     // Желтый/Оранжевый
        Information  // Зеленый/Синий
    }

    public class NotificationMessage
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public int DurationSeconds { get; set; }
    }

    public class NotificationService
    {
        private static NotificationService? _instance;
        private readonly Queue<NotificationMessage> _notificationQueue;
        private bool _isShowingNotification;

        public static NotificationService Instance
        {
            get
            {
                _instance ??= new NotificationService();
                return _instance;
            }
        }

        private NotificationService()
        {
            _notificationQueue = new Queue<NotificationMessage>();
            _isShowingNotification = false;
        }

        // Показать уведомление
        public void Show(string title, string message, NotificationType type)
        {
            var notification = new NotificationMessage
            {
                Title = title,
                Message = message,
                Type = type,
                DurationSeconds = type switch
                {
                    NotificationType.Critical => 10,
                    NotificationType.Warning => 7,
                    NotificationType.Information => 5,
                    _ => 5
                }
            };

            Application.Current.Dispatcher.Invoke(() =>
            {
                _notificationQueue.Enqueue(notification);
                if (!_isShowingNotification)
                {
                    ProcessQueue();
                }
            });
        }

        // Обработка очереди
        private async void ProcessQueue()
        {
            if (_notificationQueue.Count == 0)
            {
                _isShowingNotification = false;
                return;
            }

            _isShowingNotification = true;
            var notification = _notificationQueue.Dequeue();

            // Создаем окно уведомления
            var toastWindow = new Controls.ToastNotification(notification);
            toastWindow.Show();

            // Ждем указанное время
            await Task.Delay(notification.DurationSeconds * 1000);

            toastWindow.Close();

            // Показываем следующее
            ProcessQueue();
        }

        // Логирование уведомлений
        public void LogNotification(string title, string message, NotificationType type)
        {
            var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{type}] {title}: {message}";
            //File.AppendAllText("notifications.log", logMessage + Environment.NewLine);
        }
    }
}