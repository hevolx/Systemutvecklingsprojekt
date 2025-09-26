using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    public class Region
    {
        [Key]
        public int RegionId { get; set; }
        public required string Name { get; set; }

        // 1 -> * (Region har många Restaurants)
        public ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
        public int RestaurantCount => Restaurants?.Count ?? 0;
    }
}
