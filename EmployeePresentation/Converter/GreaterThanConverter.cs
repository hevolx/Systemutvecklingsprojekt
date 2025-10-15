using System;
using System.Globalization;
using System.Windows.Data;

namespace EmployeePresentation.Converter
{
    /// <summary>
    /// Konverterar ett värde för att kontrollera om det är större än ett parameter-värde
    /// </summary>
    public class GreaterThanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return false;

            if (int.TryParse(value.ToString(), out int valueInt) && 
                int.TryParse(parameter.ToString(), out int parameterInt))
            {
                return valueInt > parameterInt;
            }

            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
