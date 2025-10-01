using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public abstract class User
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }

        [NotMapped] // Detta gör att egenskapen inte lagras i databasen
        public string FullName => $"{FirstName} {LastName}";
    }
}
