using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Trader.class_
{
    public class ColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null && byte.TryParse(value.ToString(), out byte discount))
            {
                if (discount > 15)
                {
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#2E8B57");
                }
            }
            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}