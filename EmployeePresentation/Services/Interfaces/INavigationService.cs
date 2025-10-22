using Entities.Model;
using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface INavigationService
    {

        //void NavigateToCustomerRegisterView();
        void NavigateToAdminView();
        void NavigateToWaiterView();
        void NavigateToRestaurantManagerView();
        void NavigateToMenuItemView();
        void CloseCurrentWindow(Window currentWindow);
        void CloseCurrentWindow();
        void LogOut();
        void NavigateToCustomerManagementView();
        void NavigateToEmailView();
        bool NavigateToUpdateBookingView(Booking booking, Customer customer);
        
        /// <summary>
        /// Öppnar ReceiptDialog för betalning
        /// </summary>
        /// <param name="table">Bordet (kan vara null för Takeaway)</param>
        /// <param name="booking">Bokningen som ska betalas</param>
        /// <returns>ReceiptDialogResult med betalningsinfo om lyckad, null om avbruten</returns>
        ReceiptDialogResult? ShowReceiptDialog(Table? table, Booking booking);
    }
    
    /// <summary>
    /// Resultat från ReceiptDialog
    /// </summary>
    public class ReceiptDialogResult
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public Customer? FoundCustomer { get; set; }
    }
}
