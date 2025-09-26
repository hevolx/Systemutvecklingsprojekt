using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    public abstract class Employee : User
    {
        [Key]
        public int EmployeeId { get; set; }
        public required string Password { get; set; }
        // * -> 1 (många employees per restaurang)
        public required int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        // Employee has many Loggings 1..* <-> Logging has one Employee 1..1
        public ICollection<Logging> Loggings { get; set; }
    }
}
