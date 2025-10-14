# FIX: Bokningar per personal visas nu korrekt!

## Problem som identifierades:
? Totala bokningar visades korrekt  
? Men bokningar per personal visades **INTE** - alla anställda hade 0 bokningar

## Orsak:
Seed-datan i `RestoNationContext.cs` hade **INGEN `EmployeeId`** på bokningarna:

```csharp
// FÖRE (FELAKTIGT):
new { BookingId = 1, CustomerId = 1, RestaurantId = 2, Date = ..., Type = ... }
//                    ? EmployeeId saknas!
```

Detta gjorde att alla bokningar i databasen hade `EmployeeId = NULL`, så de kunde inte kopplas till någon anställd.

## Lösning:
? **Lagt till Employee->Bookings relation** i OnModelCreating  
? **Uppdaterat seed-data** med EmployeeId på alla bokningar  
? **Skapat migration** och applicerat till databasen

### Nya ändringar i RestoNationContext.cs:

#### 1. Relation konfiguration:
```csharp
// Employee -> Bookings (bokningar skapade av anställd)
modelBuilder.Entity<Booking>()
    .HasOne(b => b.Employee)
    .WithMany(e => e.Bookings)
    .HasForeignKey(b => b.EmployeeId)
    .OnDelete(DeleteBehavior.SetNull);
```

#### 2. Uppdaterad seed data:
```csharp
modelBuilder.Entity<Booking>().HasData(
    // Booking 1 - Ingen anställd kopplad (äldre bokning)
    new { BookingId = 1, CustomerId = 1, RestaurantId = 2, EmployeeId = (int?)null, ... },
    
    // Booking 2 - Skapad av Maria (EmployeeId = 5)
    new { BookingId = 2, CustomerId = 2, RestaurantId = 1, EmployeeId = 5, ... },
    
    // Booking 3 - Skapad av Oskar (EmployeeId = 4)
    new { BookingId = 3, CustomerId = 1, RestaurantId = 1, EmployeeId = 4, ... },
    
    // Booking 4 - Skapad av Maria (EmployeeId = 5)
    new { BookingId = 4, CustomerId = 2, RestaurantId = 1, EmployeeId = 5, ... },
    
    // Booking 5 - Skapad av Oskar (EmployeeId = 4)
    new { BookingId = 5, CustomerId = 1, RestaurantId = 1, EmployeeId = 4, ... }
);
```

## Resultat för Restaurant ID 1 (Havsbris):

| Anställd | Bokningar |
|----------|-----------|
| **Maria Svensson** | 2 bokningar (ID: 2, 4) |
| **Oskar Lind** | 2 bokningar (ID: 3, 5) |
| Lars Nilsson | 0 bokningar |
| Eva Johansson | 0 bokningar |

**Totalt:** 4 bokningar för restaurangen

## Test av funktionen:

1. ? Logga in som restaurangchef (Lars eller Eva) för Restaurant ID 1
2. ? Statistikvyn ska nu visa:
   - **Totalt antal bokningar:** 4
   - **Maria Svensson:** 2 bokningar
   - **Oskar Lind:** 2 bokningar
   - **Lars Nilsson:** 0 bokningar
   - **Eva Johansson:** 0 bokningar

## Migration:
- ? Migration skapad: `UpdateBookingSeedDataWithEmployeeId`
- ? Migration applicerad till databasen
- ? Databasen uppdaterad med nya seed-värden

## Nästa gång du skapar bokningar:
Glöm inte att sätta `EmployeeId` när nya bokningar skapas:

```csharp
var newBooking = new Booking
{
    CustomerId = customerId,
    RestaurantId = restaurantId,
    EmployeeId = currentEmployee.EmployeeId,  // ? Viktigt!
    Date = bookingDate,
    NumberOfGuests = numberOfGuests,
    Type = Booking.BookingType.Dinner
};
```

---

**Status:** ? Problem löst! Statistiken visar nu korrekt antal bokningar per personal.
