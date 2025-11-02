using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public class Customer : User
    {
        [Key]
        public int CustomerId { get; set; }

        public Loyalty LoyaltyLevel { get; set; }
        
        /// <summary>
        /// Lagrar kundens lojalitetspoäng
        /// </summary>
        public int LoyaltyPoints { get; set; }
 
        /// <summary>
        /// Anger om kunden ska räknas i lojalitetsprogrammet
        /// Sant om e-postadress finns, annars falskt (poäng räknas bara vid e-post)
        /// </summary>
        public bool IsLoyaltyMember { get; set; }
   
        public enum Loyalty
        {
            None = -1,
            Bronze = 0,
            Silver = 40,
            Gold = 75
        }
 
        // 1 -> 0..* (många Bookings per Customer), ska kunna vara nullable då en kund kan ha inga bokningar.
        public ICollection<Booking>? Bookings { get; set; }
        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        /// <summary>
        /// Beräknar lojalitetsnivå baserat på poäng-intervaller
        /// -1 = None, 0-39 = Bronze, 40-74 = Silver, 75+ = Gold
        /// Returnerar None om kunden inte är medlem, oavsett poäng
        /// </summary>
        public Loyalty CalculateLoyaltyLevel()
        {
            // Om kunden inte är medlem, returnera alltid None
            if (!IsLoyaltyMember)
                return Loyalty.None;

            return LoyaltyPoints switch
            {
                >= 0 and < 40 => Loyalty.Bronze,
                >= 40 and < 75 => Loyalty.Silver,
                >= 75 => Loyalty.Gold,
                _ => Loyalty.None
            };
        }
    }
}
