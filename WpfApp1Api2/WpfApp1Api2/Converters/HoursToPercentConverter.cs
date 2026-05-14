using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfApp1Api2.Converters
{
    /// <summary>
    /// Конвертирует часы ресурса (0-10000) в проценты (0-100) для ProgressBar
    /// </summary>
    public class HoursToPercentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is long hours)
            {
                // Эмуляция: считаем, что 10000 часов = 100% загрузки
                double percent = Math.Min(100, Math.Max(0, (double)hours / 100));
                return percent;
            }
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}