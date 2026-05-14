using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;

namespace WpfApp1Api2.Controls
{
    public partial class ToastNotification : Window
    {
        public ToastNotification(Services.NotificationMessage message)
        {
            InitializeComponent();

            TitleText.Text = message.Title;
            MessageText.Text = message.Message;

            // Установка цветов и иконок в зависимости от типа
            switch (message.Type)
            {
                case Services.NotificationType.Critical:
                    NotificationBorder.Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Красный
                    IconText.Text = "❌";
                    TitleText.Foreground = Brushes.White;
                    MessageText.Foreground = Brushes.White;
                    break;

                case Services.NotificationType.Warning:
                    NotificationBorder.Background = new SolidColorBrush(Color.FromRgb(241, 196, 15)); // Желтый
                    IconText.Text = "⚠️";
                    TitleText.Foreground = Brushes.Black;
                    MessageText.Foreground = Brushes.Black;
                    break;

                case Services.NotificationType.Information:
                    NotificationBorder.Background = new SolidColorBrush(Color.FromRgb(46, 204, 113)); // Зеленый
                    IconText.Text = "✓";
                    TitleText.Foreground = Brushes.White;
                    MessageText.Foreground = Brushes.White;
                    break;
            }

            // Позиционирование в правом верхнем углу
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;

            Left = screenWidth - Width - 20;
            Top = screenHeight - Height - 100; // Отступ сверху
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}