using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public class Logging
    {
        [Key]
        public int LoggingId { get; set; }

        // * -> 1 (många Loggings per Employee)
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime DateTime { get; set; }
        public LoggingModule Module { get; set; }
        public required string Event { get; set; }

        /// <summary>
        /// Computed property för att visa modulnamn som sträng
        /// </summary>
        [NotMapped]
        public string ModuleName => Module.ToString();

        /// <summary>
        /// Computed property för att visa anställdens namn
        /// </summary>
        [NotMapped]
        public string EmployeeName => Employee != null ? $"{Employee.FirstName} {Employee.LastName}" : "System";

        public enum LoggingModule
        {
            Employee,
            Customer,
            Order,
            Booking,
            MenuItem
        }
    }
}
