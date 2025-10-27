using Entities.Model;

namespace EmployeePresentation.Services.Interfaces
{
    /// <summary>
    /// Interface för bokningsservice
    /// Följer Dependency Inversion Principle - andra klasser beror på denna abstraktion
    /// </summary>
    public interface IBookingService
    {
        /// <summary>
        /// Event som triggas när en ny bokning har skapats
        /// </summary>
        event EventHandler<BookingCreatedEventArgs>? BookingCreated;

        /// <summary>
        /// Notifierar prenumeranter om att en bokning har skapats
        /// </summary>
        void NotifyBookingCreated(Booking booking);
    }

    /// <summary>
    /// Event args för BookingCreated event
    /// </summary>
    public class BookingCreatedEventArgs : EventArgs
    {
        public Booking Booking { get; }

        public BookingCreatedEventArgs(Booking booking)
        {
            Booking = booking;
        }
    }
}
