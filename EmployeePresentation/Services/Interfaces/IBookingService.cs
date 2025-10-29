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
        /// Event som triggas när en bokning har uppdaterats
        /// </summary>
        event EventHandler<BookingUpdatedEventArgs>? BookingUpdated;

        /// <summary>
        /// Notifierar prenumeranter om att en bokning har skapats
        /// </summary>
        void NotifyBookingCreated(Booking booking);

        /// <summary>
        /// Notifierar prenumeranter om att en bokning har uppdaterats
        /// </summary>
        void NotifyBookingUpdated(Booking booking);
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

    /// <summary>
    /// Event args för BookingUpdated event
    /// </summary>
    public class BookingUpdatedEventArgs : EventArgs
    {
        public Booking Booking { get; }

        public BookingUpdatedEventArgs(Booking booking)
        {
            Booking = booking;
        }
    }
}
