using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace EmployeePresentation.View.UserControls
{
    /// <summary>
    /// Interaction logic for TableBill.xaml
    /// </summary>
    public partial class TableStatus : UserControl
    {
        public TableStatus()
        {
            InitializeComponent();
        }
    }

    /// <summary>
    /// Converter som inverterar boolean för visibility
    /// </summary>
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? Visibility.Collapsed : Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
