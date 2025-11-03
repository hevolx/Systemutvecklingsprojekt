using System.Globalization;
using System.Windows.Data;

namespace EmployeePresentation.Converter
{
    /// <summary>
    /// Konverterar IsRestaurantSpecific boolean till läslig menytyp-sträng
    /// </summary>
    public class MenuItemTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isRestaurantSpecific)
            {
                return isRestaurantSpecific ? "Lokal rätt" : "Grundmeny";
            }
            return "Okänd";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
