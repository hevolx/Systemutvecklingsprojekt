# STATISTIK: Visa endast Waiters och RestaurantManagers

## Ändring gjord i StatisticsService.cs

### Problem:
Statistiken visade **alla anställda** på restaurangen, inklusive:
- VD
- Admin
- RestaurantManager (som inte genomför bokningar)

Men endast **Waiter** och vissa **RestaurantManager** genomför faktiskt bokningar.

### Lösning:
Filtrerar nu anställda baserat på deras typ:

```csharp
// Hämta endast Waiters och RestaurantManagers för restaurangen
var employees = _unitOfWork.Employees.GetAll()
    .Where(e => e.RestaurantId == restaurantId && 
               (e is Waiter || e is RestaurantManager))
    .ToList();
```

### FÖRE:
Statistiken visade:
- ? Oskar Lind (Waiter) - 2 bokningar
- ? Maria Svensson (Waiter) - 2 bokningar
- ? Lars Nilsson (RestaurantManager) - 0 bokningar
- ? Eva Johansson (RestaurantManager) - 0 bokningar
- ? Sten Hård (VD) - 0 bokningar (om han fanns på restaurangen)

### EFTER:
Statistiken visar nu endast:
- ? Oskar Lind (Waiter) - 2 bokningar
- ? Maria Svensson (Waiter) - 2 bokningar
- ? Lars Nilsson (RestaurantManager) - 0 bokningar
- ? Eva Johansson (RestaurantManager) - 0 bokningar

**OBS:** RestaurantManagers visas fortfarande (även om de har 0 bokningar) eftersom de **kan** genomföra bokningar enligt systemdesignen.

### Teknisk förklaring:

**Entity Framework TPH (Table Per Hierarchy):**
Alla Employee-typer lagras i samma tabell med en `EmployeeType`-kolumn:
```
Employees-tabellen:
| EmployeeId | FirstName | LastName | EmployeeType        |
|------------|-----------|----------|---------------------|
| 1          | Sten      | Hård     | VD                  |
| 2          | Lars      | Nilsson  | RestaurantManager   |
| 3          | Eva       | Johansson| RestaurantManager   |
| 4          | Oskar     | Lind     | Waiter              |
| 5          | Maria     | Svensson | Waiter              |
```

**LINQ-filter med `is`-operator:**
```csharp
(e is Waiter || e is RestaurantManager)
```

Detta filtrerar C#-objekten baserat på deras verkliga typ, vilket sedan översätts till SQL:
```sql
WHERE RestaurantId = @restaurantId 
  AND EmployeeType IN ('Waiter', 'RestaurantManager')
```

### Resultat:
? Statistiken visar nu endast relevant personal som kan genomföra bokningar  
? Renare och mer fokuserad statistikvy  
? Bättre användarupplevelse för restaurangchefen  

### Om du vill ändra detta senare:
Om du vill lägga till eller ta bort fler employee-typer från statistiken, ändra bara filtret:

```csharp
// Exempel: Visa endast Waiters
.Where(e => e.RestaurantId == restaurantId && e is Waiter)

// Exempel: Visa alla utom VD
.Where(e => e.RestaurantId == restaurantId && !(e is VD))
```
