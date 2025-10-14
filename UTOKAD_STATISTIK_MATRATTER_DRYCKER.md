# UTÖKAD STATISTIKMODUL: Maträtter & Drycker

## ? Ny statistik implementerad!

Din statistikmodul har nu utökats med **statistik över maträtter och drycker** som säljs mest och minst!

---

## ?? Vad som lagts till

### **Tidigare (Endast bokningar):**
```
? Totalt antal bokningar
? Bokningar per personal
```

### **Nu (Komplett statistik):**
```
? Totalt antal bokningar
? Bokningar per personal
? Mest sålda maträtter (Top 5)      ? NYT!
? Minst sålda maträtter (Bottom 5)  ? NYT!
? Mest sålda drycker (Top 5)        ? NYT!
? Minst sålda drycker (Bottom 5)    ? NYT!
```

---

## ?? Layout i vyn

```
??????????????????????????????????????????????????????????
? ?? Bokningsstatistik                                   ?
?                                                        ?
? [Filter: Alla | Vecka | 30 dagar | Månad ?]          ?
?                                                        ?
? ??????????????????????????????????????????????????   ?
? ? Totalt antal bokningar: 4                      ?   ?
? ??????????????????????????????????????????????????   ?
?                                                        ?
? ??????????????????????????????????????????????????   ?
? ? ?? Bokningar per personal                      ?   ?
? ? Maria: 2  |  Oskar: 2                          ?   ?
? ??????????????????????????????????????????????????   ?
?                                                        ?
? ???????????????????????? ????????????????????????   ?
? ? ??? Mest sålda mat    ? ? ?? Minst sålda mat   ?   ?
? ? Grillad lax: 10      ? ? Vegetarisk: 1        ?   ?
? ? Biff Tartar: 8       ? ? Renskavsgryta: 2     ?   ?
? ???????????????????????? ????????????????????????   ?
?                                                        ?
? ???????????????????????? ????????????????????????   ?
? ? ?? Mest sålda dryck  ? ? ?? Minst sålda dryck ?   ?
? ? Läsk: 15             ? ? Kaffe: 2             ?   ?
? ? Öl: 12               ? ? Vin: 3               ?   ?
? ???????????????????????? ????????????????????????   ?
??????????????????????????????????????????????????????????
```

---

## ?? Teknisk implementation

### **1. IStatisticsService.cs (Nya metoder):**
```csharp
// Maträttsstatistik
Dictionary<string, int> GetTopFoodItems(int restaurantId, TimeFilter filter, int? year, int? month, int topCount = 5);
Dictionary<string, int> GetBottomFoodItems(int restaurantId, TimeFilter filter, int? year, int? month, int bottomCount = 5);

// Drycksstatistik
Dictionary<string, int> GetTopDrinkItems(int restaurantId, TimeFilter filter, int? year, int? month, int topCount = 5);
Dictionary<string, int> GetBottomDrinkItems(int restaurantId, TimeFilter filter, int? year, int? month, int bottomCount = 5);
```

### **2. StatisticsService.cs (Logik):**
```csharp
private Dictionary<string, int> GetMenuItemsByCategory(
    int restaurantId, 
    MenuItem.MenuItemCategory category, 
    TimeFilter filter, 
    int? year, 
    int? month, 
    int count, 
    bool top)
{
    // Hämta Orders via Table.RestaurantId
    var ordersQuery = _unitOfWork.Orders.GetAll()
        .Where(o => o.Table.RestaurantId == restaurantId)
        .AsQueryable();

    // Tillämpa tidsfilter på Orders
    ordersQuery = ApplyDateFilterOrders(ordersQuery, dateRange);

    // Hämta OrderItems med rätt kategori
    var menuItemStats = ordersQuery
        .SelectMany(o => o.OrderItems)
        .Where(oi => oi.MenuItem.Category == category)
        .GroupBy(oi => oi.MenuItem.Name)
        .Select(g => new { Name = g.Key, Count = g.Sum(oi => oi.Quantity) })
        .ToList();

    // Sortera (top eller bottom)
    var result = top 
        ? menuItemStats.OrderByDescending(x => x.Count).Take(count)
        : menuItemStats.OrderBy(x => x.Count).Take(count);

    return result.ToDictionary(x => x.Name, x => x.Count);
}
```

### **3. StatisticsViewModel.cs (Nya properties):**
```csharp
[ObservableProperty]
private ObservableCollection<MenuItemStatistic> topFoodItems = new();

[ObservableProperty]
private ObservableCollection<MenuItemStatistic> bottomFoodItems = new();

[ObservableProperty]
private ObservableCollection<MenuItemStatistic> topDrinkItems = new();

[ObservableProperty]
private ObservableCollection<MenuItemStatistic> bottomDrinkItems = new();

public class MenuItemStatistic
{
    public string ItemName { get; set; } = string.Empty;
    public int SoldCount { get; set; }
}
```

---

## ?? UI Design

### **Färgschema:**

| Statistiktyp | Färg | Emoji |
|--------------|------|-------|
| Mest sålda maträtter | Grön (#27ae60) | ??? |
| Minst sålda maträtter | Röd (#e74c3c) | ?? |
| Mest sålda drycker | Blå (#3498db) | ?? |
| Minst sålda drycker | Orange (#e67e22) | ?? |

### **DataGrid styling:**
```xml
<!-- Mest sålda maträtter (Grön) -->
<DataGrid.ColumnHeaderStyle>
    <Setter Property="Background" Value="#27ae60"/>
    <Setter Property="Foreground" Value="White"/>
</DataGrid.ColumnHeaderStyle>

<!-- Minst sålda maträtter (Röd) -->
<DataGrid.ColumnHeaderStyle>
    <Setter Property="Background" Value="#e74c3c"/>
    <Setter Property="Foreground" Value="White"/>
</DataGrid.ColumnHeaderStyle>
```

---

## ?? Hur data hämtas

### **Från Orders till MenuItems:**
```
1. Order (via Table.RestaurantId = 1)
   ?
2. OrderItems (många per Order)
   ?
3. MenuItem (med Category: Middag/Lunch/Dryck)
   ?
4. Gruppera per MenuItem.Name
   ?
5. Summera Quantity per MenuItem
   ?
6. Sortera (Top/Bottom 5)
```

### **Datumfiltrering:**
```csharp
// Orders använder CreatedAt (DateTime)
private IQueryable<Order> ApplyDateFilterOrders(
    IQueryable<Order> query, 
    (DateOnly? StartDate, DateOnly? EndDate) dateRange)
{
    if (dateRange.StartDate.HasValue)
    {
        var startDateTime = dateRange.StartDate.Value.ToDateTime(TimeOnly.MinValue);
        query = query.Where(o => o.CreatedAt >= startDateTime);
    }
    
    if (dateRange.EndDate.HasValue)
    {
        var endDateTime = dateRange.EndDate.Value.ToDateTime(TimeOnly.MaxValue);
        query = query.Where(o => o.CreatedAt <= endDateTime);
    }
    
    return query;
}
```

---

## ?? Användningsscenarier

### **Scenario 1: Identifiera populära rätter**
```
Restaurangchef:
"Vilka maträtter är mest populära?"

Statistik:
??? Mest sålda maträtter:
1. Grillad lax: 25 st
2. Biff Tartar: 18 st
3. Ryggbiff: 15 st

Åtgärd:
? Öka lager för populära råvaror
? Utbilda personal extra på dessa rätter
? Marknadsför på sociala medier
```

### **Scenario 2: Optimera meny**
```
Restaurangchef:
"Vilka rätter säljer dåligt?"

Statistik:
?? Minst sålda maträtter:
1. Vegetarisk lasagne: 2 st
2. Renskavsgryta: 3 st

Åtgärd:
? Ta bort från menyn
? Sänk pris för att testa
? Förändra recept
? Ersätt med något annat
```

### **Scenario 3: Drycksoptimering**
```
Restaurangchef:
"Vilka drycker går bäst?"

Statistik:
?? Mest sålda drycker:
1. Läsk 33cl: 45 st
2. Öl (tap): 38 st
3. Vin: 22 st

?? Minst sålda drycker:
1. Kaffe/te: 5 st

Åtgärd:
? Säkerställ lager för läsk och öl
? Kampanj på kaffe med mat
```

### **Scenario 4: Tidsbaserad analys**
```
Filter: Senaste veckan

??? Mest sålda: Grillad lax (10 st)
?? Minst sålda: Vegetarisk lasagne (0 st)

Filter: Januari 2025

??? Mest sålda: Biff Tartar (25 st)
?? Minst sålda: Ärtsoppa (3 st)

Insikt:
? Grillad lax är populär just nu
? Biff Tartar var populär i januari
? Säsongsvariationer synliga
```

---

## ?? Testscenarier

### **Test 1: Se all statistik**
```
1. Logga in som restaurangchef
2. Se automatiskt "Alla bokningar"
3. Scrolla ner för att se:
   ? Bokningar per personal
   ? Mest/Minst sålda maträtter
   ? Mest/Minst sålda drycker
```

### **Test 2: Filtrera på senaste veckan**
```
1. Klicka "?? Senaste veckan"
2. All statistik uppdateras:
   ? Bokningar
   ? Maträtter
   ? Drycker
3. Visar endast data från senaste veckan
```

### **Test 3: Välj specifik månad**
```
1. Välj "Januari 2025" från dropdown
2. All statistik uppdateras
3. Visar endast data från januari
4. Om inga orders: Tomma listor (normalt)
```

### **Test 4: Jämför månader**
```
1. Januari 2025:
   - Grillad lax: 25 st
   - Läsk: 45 st

2. December 2024:
   - Biff Tartar: 30 st
   - Vin: 55 st

3. Insikt: Julmat mer populär i december
```

---

## ?? Datastruktur

### **MenuItemStatistic:**
```csharp
public class MenuItemStatistic
{
    public string ItemName { get; set; }  // "Grillad lax"
    public int SoldCount { get; set; }    // 25
}
```

### **Exempel-data:**
```csharp
TopFoodItems:
[
    { ItemName: "Grillad lax", SoldCount: 25 },
    { ItemName: "Biff Tartar", SoldCount: 18 },
    { ItemName: "Ryggbiff", SoldCount: 15 }
]

BottomFoodItems:
[
    { ItemName: "Vegetarisk lasagne", SoldCount: 2 },
    { ItemName: "Renskavsgryta", SoldCount: 3 }
]
```

---

## ? Fördelar

| Tidigare | Nu |
|----------|-----|
| Endast bokningsstatistik | **Komplett affärsinsikt** |
| Ingen produktstatistik | **Förstår vad kunder vill ha** |
| Svårt att optimera meny | **Datadrivet meny-beslut** |
| Ingen lagerplanering | **Förutsägbar lagerhantering** |
| Ingen trendanalys | **Identifiera trender tidigt** |

---

## ?? Affärsvärde

### **För Restaurangchefen:**
1. **Optimera meny** - Ta bort oförsålda rätter
2. **Planera inköp** - Köp rätt mängd råvaror
3. **Marknadsföring** - Marknadsför populära rätter
4. **Personalutbildning** - Fokusera på populära rätter
5. **Prissättning** - Justera priser baserat på popularitet

### **För Restaurangen:**
1. **Minska svinn** - Köp mindre av oförsålda produkter
2. **Öka försäljning** - Fokus på populära rätter
3. **Bättre kundupplevelse** - Alltid tillgängliga favoriter
4. **Ekonomisk styrning** - Datadrivna beslut
5. **Konkurrensfördel** - Snabbare anpassning till trender

---

## ?? Sammanfattning

**Tillagt:**
- ? Statistik för mest sålda maträtter (Top 5)
- ? Statistik för minst sålda maträtter (Bottom 5)
- ? Statistik för mest sålda drycker (Top 5)
- ? Statistik för minst sålda drycker (Bottom 5)
- ? Tidsfiltrering på all ny statistik
- ? Scroll-funktion för att se all data
- ? Färgkodad UI för snabb översikt
- ? Maximerad fönsterstorlek (800x1200)

**Resultat:**
En komplett statistikmodul som ger restaurangchefen **full insikt** i både bokningar och produktförsäljning! ????
