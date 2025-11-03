using System.Globalization;
using System.Windows.Data;
using Entities.Model;

namespace EmployeePresentation.Converter
{
    public class CategoryToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var selectedCategory = value as MenuItem.MenuItemCategory?;
            
            if (parameter is string parameterString)
            {
                if (parameterString == "Alla")
                {
                    return selectedCategory == null;
                }
                
                if (Enum.TryParse<MenuItem.MenuItemCategory>(parameterString, out var paramCategory))
                {
                    return selectedCategory == paramCategory;
                }
            }

            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((bool)value && parameter is string parameterString)
            {
                if (parameterString == "Alla")
                    return null; // Representerar ingen kategori vald

                if (Enum.TryParse<MenuItem.MenuItemCategory>(parameterString, out var category))
                {
                    return category;
                }
            }

            return null;
        }
    }
}