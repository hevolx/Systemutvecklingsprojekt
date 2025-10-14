# Statistikfunktion - Implementation med EmployeeId i Booking

## Genomförda ändringar

### 1. **Entities\Model\Booking.cs**
- ? Lagt till `EmployeeId` (nullable int) för att spåra vilken anställd som skapade bokningen
- ? Lagt till `Employee` navigation property för relationen

```csharp
// * -> 1 (många Bookings per Employee) - Anställd som skapade bokningen
public int? EmployeeId { get; set; }
public Employee? Employee { get; set; }
```

### 2. **Entities\Model\Employee.cs**
- ? Lagt till `Bookings` collection för att stödja navigation från Employee till Booking

```csharp
// Employee has many Bookings 1..* <-> Booking has one Employee 0..1
public ICollection<Booking>? Bookings { get; set; }
```

### 3. **EmployeePresentation\Services\StatisticsService.cs**
- ? Uppdaterat `GetBookingsPerStaff()` för att använda direkt EmployeeId-koppling
- ? Tar bort beroendet av Logging-systemet
- ? Ger mer exakt statistik baserad på faktiska bokningar

```csharp
int bookingCount = _unitOfWork.Bookings.GetAll()
    .Count(b => b.RestaurantId == restaurantId && 
                b.EmployeeId == employee.EmployeeId);
```

### 4. **Databasmigration**
- ? Skapad migration: `AddEmployeeIdToBooking`
- ? Applicerat till databasen
- ? Ny kolumn `EmployeeId` finns nu i `Bookings`-tabellen

## Så här fungerar det nu

### **Tidigare (med Logging):**
? Räknade loggningshändelser (kunde räkna samma bokning flera gånger)
? Krävde att loggning skapades när bokning gjordes
? Osäker datakoppling

### **Nu (med EmployeeId):**
? Räknar faktiska bokningar direkt
? Enkel och pålitlig koppling mellan Booking och Employee
? Ingen risk för dubbelräkning

## Användning i applikationen

När en bokning skapas, måste du nu sätta `EmployeeId`:

```csharp
var newBooking = new Booking
{
    CustomerId = customer.CustomerId,
    RestaurantId = restaurant.RestaurantId,
    EmployeeId = currentEmployee.EmployeeId,  // ? Viktigt!
    Date = bookingDate,
    NumberOfGuests = numberOfGuests,
    Type = Booking.BookingType.Dinner
};

_unitOfWork.Bookings.Add(newBooking);
_unitOfWork.Save();
```

## Nästa steg

För att statistiken ska visa korrekta värden behöver du:

1. **Uppdatera befintlig bokningskod** för att sätta `EmployeeId` när bokningar skapas
2. **Migrera befintlig data** (om du har bokningar utan EmployeeId i databasen)
3. **Testa statistikfunktionen** genom att skapa några testbokningar

## Testning

Du kan testa genom att:
1. Logga in som restaurangchef
2. Skapa några bokningar (om du har den funktionen)
3. Öppna statistikvyn i RestaurantManagerView
4. Verifiera att antalet bokningar per personal visas korrekt
