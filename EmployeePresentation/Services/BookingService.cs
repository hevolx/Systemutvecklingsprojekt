using EmployeePresentation.Services.Interfaces;
using Entities.Model;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Implementering av IBookingService
    /// Följer Singleton pattern - en enda instans delas mellan alla ViewModels
    /// Följer Observer pattern - meddelar prenumeranter när bokningar skapas
    /// </summary>
    public class BookingService : IBookingService
    {
        /// <summary>
        /// Event som triggas när en ny bokning har skapats
        /// </summary>
        public event EventHandler<BookingCreatedEventArgs>? BookingCreated;

        /// <summary>
        /// Notifierar prenumeranter om att en bokning har skapats
        /// </summary>
        public void NotifyBookingCreated(Booking booking)
        {
            BookingCreated?.Invoke(this, new BookingCreatedEventArgs(booking));
        }
    }
}
