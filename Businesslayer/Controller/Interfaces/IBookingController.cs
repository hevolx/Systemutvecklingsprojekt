using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface IBookingController
    {
        void AddBooking(Booking? booking, int employeeId);

        void UpdateBooking(Booking? updateBooking, int employeeId);

        void RemoveBooking(Booking? booking, int employeeId);

        Booking? GetBooking(int bookingId);
        
        Booking? GetBookingNoTracking(int bookingId);
        
        Booking? GetBookingWithCustomer(int bookingId);

        bool UpdateBookingStatus(int bookingId, Booking.BookingStatus newStatus);

        IEnumerable<Booking> GetBookingsByRestaurantAndDate(int restaurantId, DateOnly date);

        Table? FindAvailableTable(int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests);

        Table? FindAvailableTableForLunch(int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests);

        bool IsTableAvailable(int tableId, DateOnly date, TimeOnly startTime, TimeOnly endTime);

        IEnumerable<TimeOnly> GetAvailableTimeSlots(int restaurantId, DateOnly date, int numberOfGuests);

        IEnumerable<Booking> GetBookingsByCustomer(int customerId);
    }
}
