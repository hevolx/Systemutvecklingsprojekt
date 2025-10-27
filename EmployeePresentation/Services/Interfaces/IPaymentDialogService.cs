using Entities.Model;

namespace EmployeePresentation.Services.Interfaces
{
    /// <summary>
    /// Service för att hantera betalnings- och kvitto-dialogen
    /// Ansvar: Visa dialogen och returnera betalningsresultat
    /// </summary>
    public interface IPaymentDialogService
    {
        /// <summary>
        /// Öppnar ReceiptDialog för betalning
        /// </summary>
        /// <param name="table">Bordet (kan vara null för Takeaway)</param>
        /// <param name="booking">Bokningen som ska betalas</param>
        /// <returns>ReceiptDialogResult med betalningsinfo om lyckad, null om avbruten</returns>
        ReceiptDialogResult? ShowReceiptDialog(Table? table, Booking booking);
    }

    /// <summary>
    /// Resultat från ReceiptDialog - innehåller betalningsresultat och kundinfo
    /// </summary>
    public class ReceiptDialogResult
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public Customer? FoundCustomer { get; set; }
    }
}
