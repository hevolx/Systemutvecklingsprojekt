using System.Globalization;
using System.Windows.Data;
using Entities.Model;

namespace EmployeePresentation.Converter
{
    /// <summary>
    /// Konverterar Customer.Loyalty enum till läsbar swedishtext för UI
    /// </summary>
    public class LoyaltyLevelConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not Customer.Loyalty loyaltyLevel)
                return "Okänd";

            return loyaltyLevel switch
            {
                Customer.Loyalty.None => "Ingen",
                Customer.Loyalty.Bronze => "Brons",
                Customer.Loyalty.Silver => "Silver",
                Customer.Loyalty.Gold => "Guld",
                _ => "Okänd"
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string stringValue)
                return Customer.Loyalty.None;

            return stringValue switch
            {
                "Ingen" => Customer.Loyalty.None,
                "Brons" => Customer.Loyalty.Bronze,
                "Silver" => Customer.Loyalty.Silver,
                "Guld" => Customer.Loyalty.Gold,
                _ => Customer.Loyalty.None
            };
        }
    }
}
