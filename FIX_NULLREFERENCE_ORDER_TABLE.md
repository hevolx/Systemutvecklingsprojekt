# FIX: NullReferenceException på Order.Table

## ? Problem löst!

**Fel:** `System.NullReferenceException: 'Object reference not set to an instance of an object.'`  
**Orsak:** `Order.Table` returnerade `null` på grund av lazy loading i Entity Framework

---

## ?? Problemet

### **Felmeddelande:**
```
System.NullReferenceException: 'Object reference not set to an instance of an object.'
Entities.Model.Order.Table.get returned null.
```

### **Felaktig kod:**
```csharp
// GetAll() laddar INTE relaterade entiteter (lazy loading)
var ordersQuery = _unitOfWork.Orders.GetAll()
    .Where(o => o.Table.RestaurantId == restaurantId)  // ? Table är NULL!
    .AsQueryable();
```

### **Varför Table var null:**
```csharp
public IEnumerable<TEntity> GetAll()
{
    return Context.Set<TEntity>().ToList();  // ? Ingen eager loading!
}
```

Entity Framework laddar **inte automatiskt** relaterade entiteter (navigeringsegenskaper). När du hämtar `Order` med `GetAll()`, får du bara Order-objektet utan `Table`, `OrderItems`, eller `MenuItem`.

---

## ?? Lösningen

### **1. Skapat ny metod i IOrderRepository:**
```csharp
public interface IOrderRepository : IRepository<Order>
{
    /// <summary>
    /// Hämtar alla orders med inkluderade relationer för statistik
    /// </summary>
    IQueryable<Order> GetAllWithRelations();
}
```

### **2. Implementerat i OrderRepository:**
```csharp
public IQueryable<Order> GetAllWithRelations()
{
    return Context.Orders
        .Include(o => o.Table)              // ? Laddar Table
        .Include(o => o.OrderItems)          // ? Laddar OrderItems
            .ThenInclude(oi => oi.MenuItem)  // ? Laddar MenuItem för varje OrderItem
        .AsQueryable();
}
```

### **3. Uppdaterat StatisticsService:**
```csharp
// FÖRE (Fel):
var ordersQuery = _unitOfWork.Orders.GetAll()
    .Where(o => o.Table.RestaurantId == restaurantId)  // ? NullReferenceException!

// EFTER (Korrekt):
var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
    .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);  // ? Fungerar!
```

---

## ?? Eager Loading vs Lazy Loading

### **Lazy Loading (Standard):**
```csharp
var order = context.Orders.First();
// order.Table är NULL
// order.OrderItems är NULL
// order.MenuItem är NULL

// Du måste göra separata queries för att ladda relaterade data
```

### **Eager Loading (Med Include):**
```csharp
var order = context.Orders
    .Include(o => o.Table)
    .Include(o => o.OrderItems)
        .ThenInclude(oi => oi.MenuItem)
    .First();

// order.Table är LADDAD ?
// order.OrderItems är LADDAD ?
// order.OrderItems[0].MenuItem är LADDAD ?
```

---

## ?? Vad Include gör

### **Exempel på SQL som genereras:**

**Utan Include:**
```sql
SELECT * FROM Orders WHERE OrderId = 1
-- Bara Orders-tabellen
```

**Med Include:**
```sql
SELECT 
    o.*, 
    t.*, 
    oi.*, 
    mi.*
FROM Orders o
LEFT JOIN Tables t ON o.TableId = t.TableId
LEFT JOIN OrderItems oi ON o.OrderId = oi.OrderId
LEFT JOIN MenuItems mi ON oi.MenuItemId = mi.MenuItemId
WHERE o.OrderId = 1
-- Alla relaterade tabeller i en query!
```

---

## ?? Varför detta var viktigt för statistik

### **Din statistik-query:**
```csharp
var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
    .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId)
    //           ? Table måste vara laddad för att filtrera
    
var menuItemStats = ordersQuery
    .SelectMany(o => o.OrderItems)
    //              ? OrderItems måste vara laddad
    .Where(oi => oi.MenuItem.Category == category)
    //              ? MenuItem måste vara laddad
    .GroupBy(oi => oi.MenuItem.Name)
    //              ? MenuItem måste vara laddad
```

Alla dessa navigeringsegenskaper (`Table`, `OrderItems`, `MenuItem`) måste vara laddade, annars får du `NullReferenceException`!

---

## ??? Defensive Programming

Jag har också lagt till null-check:
```csharp
.Where(o => o.Table != null && o.Table.RestaurantId == restaurantId)
//          ? Defensive check
```

Detta säkerställer att även om `Table` skulle vara null av någon anledning, kraschar inte applikationen.

---

## ?? Sammanfattning av ändringar

### **Filer som ändrats:**

1. **IOrderRepository.cs**
   - ? Lagt till `IQueryable<Order> GetAllWithRelations()`

2. **OrderRepository.cs**
   - ? Implementerat `GetAllWithRelations()` med eager loading

3. **StatisticsService.cs**
   - ? Bytt från `GetAll()` till `GetAllWithRelations()`
   - ? Lagt till null-check för `Table`

---

## ?? Testning

### **Test 1: Logga in som restaurangchef**
```
1. Starta applikationen
2. Logga in (t.ex. lars@restonation.se / lars123)
3. ? Ingen NullReferenceException
4. ? Statistik laddas korrekt
```

### **Test 2: Kontrollera maträttsstatistik**
```
1. Se "Mest sålda maträtter"
2. ? Maträtter visas med antal sålda
3. Se "Minst sålda maträtter"
4. ? Fungerar korrekt
```

### **Test 3: Kontrollera drycksstatistik**
```
1. Se "Mest sålda drycker"
2. ? Drycker visas med antal sålda
3. Se "Minst sålda drycker"
4. ? Fungerar korrekt
```

---

## ?? Best Practice för framtiden

### **När du behöver relaterad data:**
```csharp
// ? FEL - Lazy loading
var orders = _unitOfWork.Orders.GetAll();
foreach (var order in orders)
{
    var tableName = order.Table.Name;  // NullReferenceException!
}

// ? RÄTT - Eager loading
var orders = _unitOfWork.Orders.GetAllWithRelations();
foreach (var order in orders)
{
    var tableName = order.Table.Name;  // Fungerar!
}
```

### **Skapa specifika metoder för olika use cases:**
```csharp
// För statistik
IQueryable<Order> GetAllWithRelations();

// För orderhantering
IQueryable<Order> GetOrdersWithItems();

// För basic listing
IEnumerable<Order> GetAll();  // Utan relations
```

---

## ? Status

- ? NullReferenceException fixad
- ? Eager loading implementerat
- ? Statistik fungerar korrekt
- ? Defensive programming tillagd
- ? Build successful

**Applikationen fungerar nu utan krasch!** ??
