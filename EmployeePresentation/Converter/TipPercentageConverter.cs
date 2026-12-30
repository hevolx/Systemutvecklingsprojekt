using System.Globalization;
using System.Windows.Data;

namespace EmployeePresentation.Converter
{
    /// <summary>
    /// Konverterar dricks-procentsats (decimal) till bool för ToggleButton-bindning
    /// Användes för att visa vilken dricksknapp som är vald
    /// </summary>
    public class TipPercentageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal tipPercentage && parameter is string tipString)
            {
                if (decimal.TryParse(tipString, out var paramTip))
                {
                    return tipPercentage == paramTip;
                }
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked && parameter is string tipString)
            {
                if (decimal.TryParse(tipString, out var result))
                {
                    return result;
                }
            }
            // StandardVärde: ingen dricks
            return 0m;
        }
    }
}
