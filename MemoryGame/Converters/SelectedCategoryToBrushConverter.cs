using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace MemoryGame.Converters
{
    public class SelectedCategoryToBrushConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is string selectedCategory && values[1] is string buttonCategory)
            {
                if (selectedCategory == buttonCategory)
                    return new SolidColorBrush(Color.FromRgb(151, 80, 79)); 
                else
                    return Brushes.Transparent; 
            }
            return Brushes.Transparent;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
