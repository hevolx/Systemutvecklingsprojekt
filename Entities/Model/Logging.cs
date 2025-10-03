using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    public class Logging
    {
        [Key]
        public int LoggingId { get; set; }

        // * -> 1 (många Loggings per Employee)
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
        public DateTime DateTime { get; set; }
        public LoggingModule Module { get; set; }
        public required string Event { get; set; }

        public enum LoggingModule
        {
            Employee,
            Customer,
            Order,
            Booking,
            Table,
            MenuItem
        }
    }
}
