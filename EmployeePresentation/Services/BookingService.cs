using EmployeePresentation.Services.Interfaces;
using Entities.Model;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Implementering av IBookingService
    /// Följer Singleton pattern - en enda instans delas mellan alla ViewModels
    /// Följer Observer pattern - meddelar prenumeranter när bokningar skapas eller uppdateras
    /// </summary>
    public class BookingService : IBookingService
    {
        /// <summary>
        /// Event som triggas när en ny bokning har skapats
        /// </summary>
        public event EventHandler<BookingCreatedEventArgs>? BookingCreated;

        /// <summary>
        /// Event som triggas när en bokning har uppdaterats
        /// </summary>
        public event EventHandler<BookingUpdatedEventArgs>? BookingUpdated;

        /// <summary>
        /// Notifierar prenumeranter om att en bokning har skapats
        /// </summary>
        public void NotifyBookingCreated(Booking booking)
        {
            BookingCreated?.Invoke(this, new BookingCreatedEventArgs(booking));
        }

        /// <summary>
        /// Notifierar prenumeranter om att en bokning har uppdaterats
        /// </summary>
        public void NotifyBookingUpdated(Booking booking)
        {
            BookingUpdated?.Invoke(this, new BookingUpdatedEventArgs(booking));
        }
    }
}
