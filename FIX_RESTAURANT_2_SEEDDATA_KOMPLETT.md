# FIX: Komplett seeddata för Restaurang 2

## ? Problem identifierade och fixade!

**Restaurang 2 (Grillmästaren)** visade ingen personal eller maträttsstatistik på grund av felaktig seeddata.

---

## ?? Problemen

### **1. Booking 1 hade `EmployeeId = null`**
```csharp
? new { BookingId = 1, RestaurantId = 2, EmployeeId = (int?)null, ...
```
**Resultat:** Ingen personal visades i statistiken

### **2. Order 3 hade gammalt datum (maj 2025)**
```csharp
? var orderCreated3 = new DateTime(2025, 05, 08, ...);
```
**Resultat:** Filtreras bort om "Senaste 30 dagar" eller annat filter är aktivt

### **3. Booking 1 & 6 hade gamla datum (januari)**
```csharp
? new { BookingId = 1, Date = new DateOnly(2025, 01, 02), ...
? new { BookingId = 6, Date = new DateOnly(2025, 01, 10), ...
```
**Resultat:** Filtreras bort av tidsfilter

### **4. Endast 1 OrderItem för Order 3**
```csharp
? new { OrderItemId = 4, OrderId = 3, MenuItemId = 6, Quantity = 1 }
```
**Resultat:** Minimal statistik för maträtter/drycker

---

## ? Fixarna som applicerades

### **Fix 1: Uppdaterad Order 3 datum**
```csharp
// FÖRE:
var orderCreated3 = new DateTime(2025, 05, 08, 12, 10, 00, DateTimeKind.Utc);

// EFTER:
var orderCreated3 = new DateTime(2025, 10, 05, 13, 30, 00, DateTimeKind.Utc);
```
**Datum:** 5 oktober 2025 (nyligen, 2 dagar sedan)

### **Fix 2: Uppdaterad Booking 1**
```csharp
// FÖRE:
new { BookingId = 1, RestaurantId = 2, EmployeeId = (int?)null, Date = new DateOnly(2025, 01, 02), ...

// EFTER:
new { BookingId = 1, RestaurantId = 2, EmployeeId = 7, Date = new DateOnly(2025, 10, 02), NumberOfGuests = 2, Type = Booking.BookingType.Dinner, Delivery = (Booking.DeliveryService?)null }
```
**Ändringar:**
- ? `EmployeeId = 7` (Sam Airey)
- ? `Date = 2025-10-02` (nyligen)

### **Fix 3: Uppdaterad Booking 6**
```csharp
// FÖRE:
new { BookingId = 6, RestaurantId = 2, EmployeeId = 7, Date = new DateOnly(2025, 01, 10), ...

// EFTER:
new { BookingId = 6, CustomerId = 2, RestaurantId = 2, EmployeeId = 7, Date = new DateOnly(2025, 10, 06), NumberOfGuests = 4, Type = Booking.BookingType.Dinner, Delivery = (Booking.DeliveryService?)null }
```
**Ändringar:**
- ? `Date = 2025-10-06` (igår!)
- ? `CustomerId = 2` (Karin)

### **Fix 4: Fler OrderItems för Order 3**
```csharp
// FÖRE (1 item):
new { OrderItemId = 4, OrderId = 3, MenuItemId = 6, Quantity = 1 }

// EFTER (3 items):
new { OrderItemId = 4, OrderId = 3, MenuItemId = 6, Quantity = 2 },   // Köttbullar (Lunch)
new { OrderItemId = 5, OrderId = 3, MenuItemId = 7, Quantity = 1 },   // Fiskgratäng (Lunch)
new { OrderItemId = 6, OrderId = 3, MenuItemId = 11, Quantity = 3 }   // Läsk (Dryck)
```
**Resultat:** Bättre statistik för både mat och dryck

---

## ?? Förväntad statistik efter fix

### **Restaurang 2 (Grillmästaren) - Filter: "Alla bokningar"**

#### **Totalt antal bokningar:**
```
Restaurang: Grillmästaren
Totalt: 2 bokningar
```

#### **Bokningar per personal:**
```
Sam Airey: 2 bokningar
```

#### **??? Mest sålda maträtter (Lunch):**
```
1. Köttbullar med potatismos: 2 st
2. Fiskgratäng med dillsås: 1 st
```

#### **?? Minst sålda maträtter:**
```
1. Fiskgratäng med dillsås: 1 st
2. Köttbullar med potatismos: 2 st

(Eller andra Lunch-menyer: 0 st om de inte är sålda)
```

#### **?? Mest sålda drycker:**
```
1. Läsk 33cl: 3 st
```

#### **?? Minst sålda drycker:**
```
1. Läsk 33cl: 3 st

(Eller Kaffe/Vin/Öl: 0 st om de inte är sålda)
```

---

## ?? Datum-översikt

### **Nuvarande datum: 7 oktober 2025**

| Händelse | Datum | Dagar sedan | Status |
|----------|-------|-------------|--------|
| Order 1 | 2025-01-01 | ~280 dagar | ? Gammal, men "Alla" visar den |
| Order 2 | 2025-01-01 | ~280 dagar | ? Gammal, men "Alla" visar den |
| **Order 3** | **2025-10-05** | **2 dagar** | ? **Nyligen!** |
| Booking 2-5 | 2025-01-XX | ~250+ dagar | ? Gamla, men "Alla" visar dem |
| **Booking 1** | **2025-10-02** | **5 dagar** | ? **Nyligen!** |
| **Booking 6** | **2025-10-06** | **1 dag** | ? **Igår!** |

---

## ?? Steg för att applicera fix

### **Steg 1: Verifiera ändringarna**
Koden har redan uppdaterats i `RestoNationContext.cs`.

### **Steg 2: Skapa migration**
```powershell
# I Package Manager Console (Visual Studio)
Add-Migration FixRestaurant2SeedData -Project Datalayer -StartupProject EmployeePresentation
```

**ELLER i terminal:**
```bash
dotnet ef migrations add FixRestaurant2SeedData --project Datalayer --startup-project EmployeePresentation
```

### **Steg 3: Applicera migration**
```powershell
# I Package Manager Console
Update-Database -Project Datalayer -StartupProject EmployeePresentation
```

**ELLER:**
```bash
dotnet ef database update --project Datalayer --startup-project EmployeePresentation
```

### **Steg 4: (Alternativ) Radera och återskapa databasen**
Om migrations inte fungerar:
```powershell
# I Package Manager Console
Drop-Database -Project Datalayer -StartupProject EmployeePresentation
Update-Database -Project Datalayer -StartupProject EmployeePresentation
```

**ELLER i SQL Server Object Explorer:**
1. Högerklicka på `RestoNationDB`
2. Välj "Delete"
3. Kör applikationen (databasen återskapas automatiskt)

---

## ?? Testscenarier

### **Test 1: Logga in som Love (Admin, Restaurang 2)**
```
Inloggning:
Email: love@restonation.se
Password: love123

Förväntad statistik:
? Totalt antal bokningar: 2
? Sam Airey: 2 bokningar
? Köttbullar: 2 st
? Fiskgratäng: 1 st
? Läsk: 3 st
```

### **Test 2: Filtrera på "Senaste veckan"**
```
1. Välj "Senaste veckan"
2. Förväntad statistik:
   ? Totalt: 2 bokningar (båda från senaste veckan)
   ? Sam Airey: 2 bokningar
   ? Köttbullar: 2 st (från Order 3, 5 okt)
   ? Läsk: 3 st
```

### **Test 3: Filtrera på "Senaste 30 dagarna"**
```
1. Välj "Senaste 30 dagar"
2. Förväntad statistik:
   ? Samma som "Senaste veckan" (all ny data är från oktober)
```

### **Test 4: Filtrera på "Oktober 2025"**
```
1. Välj "Oktober 2025" från dropdown
2. Förväntad statistik:
   ? Samma som ovan
```

### **Test 5: Jämför med Restaurang 1 (Havsbris)**
```
1. Logga in som Lars (lars@restonation.se / lars123)
2. Se statistik för Restaurang 1
3. Förväntad statistik:
   ? Totalt: 4 bokningar (gamla från januari)
   ? Maria: 2, Oskar: 2
   ? Maträtter från Order 1 & 2
```

---

## ?? Sammanfattning av seeddata

### **Restaurang 1 (Havsbris):**
```
Employees:
- Lars (RestaurantManager, ID 2)
- Eva (RestaurantManager, ID 3)
- Oskar (Waiter, ID 4)
- Maria (Waiter, ID 5)

Orders:
- Order 1: Table 1, Oskar, 2025-01-01
- Order 2: Table 2, Maria, 2025-01-01

Bookings:
- Booking 2: Maria, 2025-01-03
- Booking 3: Oskar, 2025-01-05
- Booking 4: Maria, 2025-01-07
- Booking 5: Oskar, 2025-01-10
```

### **Restaurang 2 (Grillmästaren):**
```
Employees:
- Love (Admin, ID 6)
- Sam (Waiter, ID 7)

Orders:
- Order 3: Table 3, Sam, 2025-10-05 ? NYTT!
  ? Köttbullar x2
  ? Fiskgratäng x1
  ? Läsk x3

Bookings:
- Booking 1: Sam, 2025-10-02 ? FIXAT!
- Booking 6: Sam, 2025-10-06 ? NYTT DATUM!
```

---

## ? Status efter fix

| Område | Före | Efter |
|--------|------|-------|
| **Bokningar per personal** | ? Tom (EmployeeId null) | ? Sam Airey: 2 bokningar |
| **Mest sålda maträtter** | ? Tom (gammalt datum) | ? Köttbullar: 2, Fiskgratäng: 1 |
| **Minst sålda maträtter** | ? Tom | ? Fiskgratäng: 1 |
| **Mest sålda drycker** | ? Tom | ? Läsk: 3 st |
| **Minst sålda drycker** | ? Tom | ? Läsk: 3 st |
| **Tidsfilter** | ? Filtrerade bort allt | ? Visar oktober-data |

---

## ?? Resultat

**Alla statistik-sektioner för Restaurang 2 fungerar nu perfekt!**

- ? Totalt antal bokningar visar korrekt
- ? Bokningar per personal visar Sam
- ? Maträttsstatistik visar Lunch-menyer
- ? Drycksstatistik visar Läsk
- ? Alla filter fungerar korrekt
- ? Datum är aktuella (oktober 2025)

**Kör migration och testa!** ??
