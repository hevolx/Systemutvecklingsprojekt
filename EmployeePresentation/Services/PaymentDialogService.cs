using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.View;
using EmployeePresentation.ViewModel;
using EmployeePresentation.ViewModel.WaiterViewModels;
using Entities.Model;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att hantera betalnings- och kvitto-dialogen
    /// Följer Single Responsibility Principle - endast ansvar för dialog-logik för betalning
    /// </summary>
    //public class PaymentDialogService : IPaymentDialogService
    //{
    //    private readonly IDataLoaderService _dataLoaderService;
    //    private readonly IBookingService _bookingService;
    //    private readonly IDialogService _dialogService;

    //    public PaymentDialogService(
    //        IDataLoaderService dataLoaderService,
    //        IBookingService bookingService,
    //        IDialogService dialogService)
    //    {
    //        _dataLoaderService = dataLoaderService;
    //        _bookingService = bookingService;
    //        _dialogService = dialogService;
    //    }

    //    /// <summary>
    //    /// Öppnar ReceiptDialog för betalning och returnerar betalningsresultat
    //    /// </summary>
    //    public ReceiptDialogResult? ShowReceiptDialog(Table? table, Booking booking)
    //    {
    //        var receiptViewModel = new ReceiptViewModel(
    //            _navigationService
    //            _dataLoaderService,
    //            booking);

    //        var receiptDialog = new ReceiptView(receiptViewModel);

    //        // Prenumerera på DialogService-event
    //        bool? dialogResult = null;
    //        EventHandler<DialogResultEventArgs> handler = (s, e) =>
    //        {
    //            dialogResult = e.Result;
    //            receiptDialog.DialogResult = e.Result;
    //            receiptDialog.Close();
    //        };

    //        _dialogService.DialogResultReady += handler;

    //        try
    //        {
    //            receiptDialog.ShowDialog();
    //        }
    //        finally
    //        {
    //            // Avregistrera event
    //            _dialogService.DialogResultReady -= handler;
    //        }

    //        // Om användaren bekräftade betalningen
    //        if (dialogResult == true)
    //        {
    //            return new ReceiptDialogResult
    //            {
    //                EmailAddress = receiptViewModel.EmailAddress,
    //                FoundCustomer = receiptViewModel.FoundCustomer
    //            };
    //        }

    //        return null; // Användaren avbröt
    //    }
    //}
}
