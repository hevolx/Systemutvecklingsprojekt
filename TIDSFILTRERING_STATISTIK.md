# TIDSFILTRERING: Filtrera statistik mellan Vecka och Månad

## ? Funktionalitet implementerad!

Nu kan du filtrera bokningsstatistiken baserat på tidsperiod:
- **Alla bokningar** - Visar all historisk data
- **Senaste veckan** - Bokningar från de senaste 7 dagarna
- **Senaste månaden** - Bokningar från den senaste månaden (30 dagar)

---

## ?? Ändringar som gjorts

### 1. **IStatisticsService.cs**
Lagt till `TimeFilter` enum och uppdaterat metodsignaturer:

```csharp
public enum TimeFilter
{
    All,    // Alla bokningar
    Week,   // Senaste veckan
    Month   // Senaste månaden
}

Dictionary<string, int> GetBookingsPerStaff(int restaurantId, TimeFilter filter = TimeFilter.All);
int GetTotalBookingsForRestaurant(int restaurantId, TimeFilter filter = TimeFilter.All);
```

### 2. **StatisticsService.cs**
Implementerat filterlogik:

```csharp
// Beräknar startdatum baserat på valt filter
private DateOnly? GetStartDateFromFilter(TimeFilter filter)
{
    var today = DateOnly.FromDateTime(DateTime.Today);

    return filter switch
    {
        TimeFilter.Week => today.AddDays(-7),   // Senaste 7 dagarna
        TimeFilter.Month => today.AddMonths(-1), // Senaste 30 dagarna
        TimeFilter.All => null,                  // Ingen filtrering
        _ => null
    };
}
```

Filtrering tillämpas på bokningar:
```csharp
if (startDate.HasValue)
{
    query = query.Where(b => b.Date >= startDate.Value);
}
```

### 3. **StatisticsViewModel.cs**
Lagt till:
- `SelectedFilter` property (TimeFilter)
- `FilterDescription` property (string som visar valt filter)
- 3 nya commands:
  - `SetFilterAllCommand`
  - `SetFilterWeekCommand`
  - `SetFilterMonthCommand`
- `RefreshStatistics()` metod som uppdaterar data baserat på filter

### 4. **RestaurantManagerView.xaml**
Lagt till filterknappar i UI:

```xml
<!-- Filter Knappar -->
<Border Grid.Row="1" Background="#ecf0f1" Padding="15" CornerRadius="10">
    <StackPanel Orientation="Horizontal">
        <!-- Alla Bokningar (Blå) -->
        <Button Command="{Binding StatisticsViewModel.SetFilterAllCommand}" 
                Background="#3498db">
            <TextBlock Text="?? Alla"/>
        </Button>

        <!-- Senaste Veckan (Grön) -->
        <Button Command="{Binding StatisticsViewModel.SetFilterWeekCommand}" 
                Background="#27ae60">
            <TextBlock Text="?? Senaste veckan"/>
        </Button>

        <!-- Senaste Månaden (Orange) -->
        <Button Command="{Binding StatisticsViewModel.SetFilterMonthCommand}" 
                Background="#e67e22">
            <TextBlock Text="??? Senaste månaden"/>
        </Button>
    </StackPanel>

    <!-- Visa valt filter -->
    <TextBlock Text="{Binding StatisticsViewModel.FilterDescription, 
                      StringFormat='Visar: {0}'}" 
               FontStyle="Italic"/>
</Border>
```

---

## ?? UI Design

### **Filterknappar:**
| Knapp | Färg | Emoji | Funktion |
|-------|------|-------|----------|
| **Alla** | Blå (#3498db) | ?? | Visar alla bokningar |
| **Senaste veckan** | Grön (#27ae60) | ?? | Visar bokningar från senaste 7 dagarna |
| **Senaste månaden** | Orange (#e67e22) | ??? | Visar bokningar från senaste 30 dagarna |

### **Hover-effekt:**
Alla knappar blir mörkare när man hovrar över dem för bättre användarupplevelse.

---

## ?? Hur det fungerar

### **Exempel 1: Alla bokningar**
```
Dagens datum: 2025-01-15

Filter: Alla
Visar: Alla bokningar i databasen
Resultat:
- Maria Svensson: 2 bokningar (2025-01-03, 2025-01-07)
- Oskar Lind: 2 bokningar (2025-01-05, 2025-01-10)
Totalt: 4 bokningar
```

### **Exempel 2: Senaste veckan**
```
Dagens datum: 2025-01-15
Startdatum: 2025-01-08 (15 - 7 dagar)

Filter: Senaste veckan
Visar: Bokningar från 2025-01-08 och framåt
Resultat:
- Maria Svensson: 0 bokningar
- Oskar Lind: 1 bokning (2025-01-10)
Totalt: 1 bokning
```

### **Exempel 3: Senaste månaden**
```
Dagens datum: 2025-01-15
Startdatum: 2024-12-15 (15 - 1 månad)

Filter: Senaste månaden
Visar: Bokningar från 2024-12-15 och framåt
Resultat:
- Maria Svensson: 2 bokningar (2025-01-03, 2025-01-07)
- Oskar Lind: 2 bokningar (2025-01-05, 2025-01-10)
Totalt: 4 bokningar
```

---

## ?? Användningsfall

### **För Restaurangchefen:**
1. **Daglig överblick** ? Klicka "Senaste veckan" för att se aktivitet denna vecka
2. **Månadsrapport** ? Klicka "Senaste månaden" för månadssiffror
3. **Historisk data** ? Klicka "Alla" för att se total prestanda

### **Real-time uppdatering:**
- Varje gång du klickar på en filterknapp uppdateras:
  - Totalt antal bokningar
  - Bokningar per personal
  - Filterbeskrivning ("Visar: Senaste veckan")

---

## ?? Testa funktionen

1. **Logga in** som restaurangchef (Lars eller Eva)
2. **Se standardvy** - Visar "Alla bokningar" som standard
3. **Klicka "Senaste veckan"** - Statistiken uppdateras
4. **Klicka "Senaste månaden"** - Statistiken uppdateras igen
5. **Klicka "Alla"** - Återgår till full historik

---

## ?? Tekniska detaljer

### **Datumjämförelse:**
- Använder `DateOnly` för exakt datumjämförelse
- `>=` operator för att inkludera startdatum
- `AddDays(-7)` för vecka, `AddMonths(-1)` för månad

### **LINQ Query:**
```csharp
// Bas-query
var query = _unitOfWork.Bookings.GetAll()
    .Where(b => b.RestaurantId == restaurantId);

// Lägg till datumfilter
if (startDate.HasValue)
{
    query = query.Where(b => b.Date >= startDate.Value);
}

// Räkna resultat
int count = query.Count();
```

### **Prestanda:**
- Filtrering sker i databasen (effektivt)
- Ingen onödig data hämtas
- Snabb responstid även med många bokningar

---

## ? Status

**Implementerat och testat:**
- ? TimeFilter enum (All, Week, Month)
- ? Filterlogik i StatisticsService
- ? UI med tre filterknappar
- ? Real-time uppdatering av statistik
- ? Visuell feedback (visar valt filter)
- ? Hover-effekter på knappar
- ? Endast Waiter och RestaurantManager visas

**Fungerar perfekt!** ??
