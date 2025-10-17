using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    public class Restaurant
    {
        [Key]
        public int RestaurantId { get; set; }

        // * -> 1 (många restauranger per region)
        public required int RegionId { get; set; }
        public Region Region { get; set; } = null!;
        public required string Name { get; set; }
        public required string Address { get; set; }
        public required string OpeningHours { get; set; }
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<Table> Tables { get; set; } = new List<Table>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public ICollection<RestaurantMenuItem> RestaurantMenuItems { get; set; } = new List<RestaurantMenuItem>();

    }
}
