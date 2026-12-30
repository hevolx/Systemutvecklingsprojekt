using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;

namespace Entities.Model
{
    public abstract class Employee : User
    {
        [Key]
        public int EmployeeId { get; set; }

        #region "Password"
        public byte[] PasswordHash { get; private set; } = Array.Empty<byte>();
        public byte[] PasswordSalt { get; private set; } = Array.Empty<byte>();

        [NotMapped]
        public string PlainPassword
        {
            get => string.Empty; // Av säkerhetsskäl returneras inget
            set => SetPassword(value);
        }
        
        private const int Pbkdf2Iterations = 100_000;

        /// <summary>
        /// PBKDF2-HMAC-SHA256 (lösenord, salt, iterationer, längd). Kan bytas ut av webbversionen,
        /// där .NET saknar inbyggd kryptografi och 100 000 iterationer annars tar ~40 s.
        /// </summary>
        public static Func<string, byte[], int, int, byte[]> DeriveKey { get; set; } =
            (plain, salt, iterations, length) => Rfc2898DeriveBytes.Pbkdf2(plain, salt, iterations, HashAlgorithmName.SHA256, length);

        public void SetPassword(string plain)
        {
            if (string.IsNullOrWhiteSpace(plain))
                throw new ArgumentException("Lösenord saknas.", nameof(plain));

            var salt = RandomNumberGenerator.GetBytes(16);
            PasswordSalt = salt;
            PasswordHash = DeriveKey(plain, salt, Pbkdf2Iterations, 32);
        }

        public bool VerifyPassword(string plain)
        {
            if (PasswordHash.Length == 0 || PasswordSalt.Length == 0) return false;
            var attempt = DeriveKey(plain, PasswordSalt, Pbkdf2Iterations, PasswordHash.Length);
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
