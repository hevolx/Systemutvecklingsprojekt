using System.Globalization;
using System.Windows.Data;
using EmployeePresentation.Helpers;

namespace EmployeePresentation.Converter
{
    /// <summary>
    /// Konverterar TimeFilter enum till bool för RadioButton-bindning
    /// </summary>
    public class TimeFilterToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TimeFilter filter && parameter is string filterString)
            {
                return Enum.TryParse<TimeFilter>(filterString, out var paramFilter) && filter == paramFilter;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked && parameter is string filterString)
            {
                if (Enum.TryParse<TimeFilter>(filterString, out var result))
                {
                    return result;
                }
            }
            return TimeFilter.Today;
        }
    }
}
