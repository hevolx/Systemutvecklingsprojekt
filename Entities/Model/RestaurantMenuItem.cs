using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model;

public class RestaurantMenuItem
{
    [Key]
    public int RestaurantMenuItemId { get; set; }
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;

    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    /* Nya attribut för lokala variationer */
    public decimal? LocalPrice { get; set; }
    public string? LocalDescription { get; set; }
    public bool IsAvailable { get; set; } = true;
}