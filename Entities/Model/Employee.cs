using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;

namespace Entities.Model
{
    public abstract class Employee : User
    {
        [Key]
        public int EmployeeId { get; set; }
        public bool CanManageEmployees { get; private set; } = false;

        // GrantEmployeeManagement kan enbart utföras av Admin
        public void GrantEmployeeManagement() => CanManageEmployees = true;
        public void RevokeEmployeeManagement() => CanManageEmployees = false;

        #region "Password"
        public byte[] PasswordHash { get; private set; } = Array.Empty<byte>();
        public byte[] PasswordSalt { get; private set; } = Array.Empty<byte>();

        [NotMapped]
        public string PlainPassword
        {
            get => string.Empty; // Av säkerhetsskäl returneras inget
            set => SetPassword(value);
        }
        
        public void SetPassword(string plain)
        {
            if (string.IsNullOrWhiteSpace(plain))
                throw new ArgumentException("Lösenord saknas.", nameof(plain));

            var salt = RandomNumberGenerator.GetBytes(16);
            using var derive = new Rfc2898DeriveBytes(plain, salt, 100_000, HashAlgorithmName.SHA256);
            PasswordSalt = salt;
            PasswordHash = derive.GetBytes(32);
        }

        public bool VerifyPassword(string plain)
        {
            if (PasswordHash.Length == 0 || PasswordSalt.Length == 0) return false;
            using var derive = new Rfc2898DeriveBytes(plain, PasswordSalt, 100_000, HashAlgorithmName.SHA256);
            var attempt = derive.GetBytes(PasswordHash.Length);
            return CryptographicOperations.FixedTimeEquals(attempt, PasswordHash);
        }
        #endregion

        public required int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        // Employee has many Loggings 1..* <-> Logging has one Employee 1..1, ska kunna vara nullable då en anställd kan ha inga loggar.
        public ICollection<Logging>? Loggings { get; set; }

        // Employee has many Bookings 1..* <-> Booking has one Employee 0..1, ska kunna vara nullable då en anställd kan ha inga bokningar.
        public ICollection<Booking>? Bookings { get; set; }

    }
}
