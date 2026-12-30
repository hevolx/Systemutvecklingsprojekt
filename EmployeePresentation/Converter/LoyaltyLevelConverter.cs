using System.Globalization;
using System.Windows.Data;
using Entities.Model;

namespace EmployeePresentation.Converter
{
    /// <summary>
    /// Konverterar Customer.LoyaltyPoints till läsbar svensk text för UI
    /// Använder intervall-logik: -1=Ingen, 0-39=Brons, 40-74=Silver, 75+=Guld
    /// </summary>
    public class LoyaltyLevelConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Accepterar både Loyalty enum och int (poäng)
            int points;

            if (value is Customer.Loyalty loyaltyEnum)
            {
                // Om det är enum, konvertera till int
                points = (int)loyaltyEnum;
            }
            else if (value is int intValue)
            {
                // Om det redan är int (poäng), använd direkt
                points = intValue;
            }
            else
            {
                return "Okänd";
            }

            // Använd intervall-logik för beräkning
            return points switch
            {
                -1 => "Ingen",
                >= 0 and < 40 => "Brons",
                >= 40 and < 75 => "Silver",
                >= 75 => "Guld",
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
