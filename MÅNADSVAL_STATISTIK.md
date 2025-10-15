# MÅNADSVAL: Välj specifik månad för statistik

## ? Funktionalitet implementerad!

Nu kan du välja en specifik månad istället för bara "senaste månaden"!

---

## ?? Nya funktioner

### **Filteralternativ:**
| Filter | Beskrivning |
|--------|-------------|
| ?? **Alla** | Visar all historisk data |
| ?? **Senaste veckan** | Bokningar från senaste 7 dagarna |
| ??? **Senaste 30 dagarna** | Bokningar från senaste månaden (rullande) |
| ?? **Välj månad** | Välj en specifik månad från dropdown (senaste 12 månaderna) |

---

## ?? Ändringar som gjorts

### 1. **IStatisticsService.cs**
Lagt till parametrar för år och månad:

```csharp
Dictionary<string, int> GetBookingsPerStaff(
    int restaurantId, 
    TimeFilter filter = TimeFilter.All, 
    int? year = null,    // ? NY
    int? month = null);  // ? NY

int GetTotalBookingsForRestaurant(
    int restaurantId, 
    TimeFilter filter = TimeFilter.All, 
    int? year = null,    // ? NY
    int? month = null);  // ? NY

public enum TimeFilter
{
    All,
    Week,
    Month,
    SpecificMonth  // ? NY
}
```

### 2. **StatisticsService.cs**
Implementerat logik för specifik månad:

```csharp
// Beräknar start- och slutdatum för vald månad
private (DateOnly? StartDate, DateOnly? EndDate) GetDateRangeFromFilter(
    TimeFilter filter, int? year, int? month)
{
    if (filter == TimeFilter.SpecificMonth && year.HasValue && month.HasValue)
    {
        var startDate = new DateOnly(year.Value, month.Value, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        return (startDate, endDate);
    }
    // ... andra filter
}

// Tillämpar både start- och slutdatum
private IQueryable<Booking> ApplyDateFilter(
    IQueryable<Booking> query, 
    (DateOnly? StartDate, DateOnly? EndDate) dateRange)
{
    if (dateRange.StartDate.HasValue)
        query = query.Where(b => b.Date >= dateRange.StartDate.Value);
    
    if (dateRange.EndDate.HasValue)
        query = query.Where(b => b.Date <= dateRange.EndDate.Value);
    
    return query;
}
```

### 3. **StatisticsViewModel.cs**
Lagt till månadsväljare-funktionalitet:

```csharp
// Nya properties
[ObservableProperty]
private ObservableCollection<MonthOption> availableMonths;

[ObservableProperty]
private MonthOption? selectedMonth;

[ObservableProperty]
private bool isMonthSelectorVisible = false;

// Fyller på senaste 12 månaderna
private void PopulateAvailableMonths()
{
    var today = DateTime.Today;
    for (int i = 0; i < 12; i++)
    {
        var date = today.AddMonths(-i);
        availableMonths.Add(new MonthOption
        {
            Year = date.Year,
            Month = date.Month,
            DisplayName = $"{GetMonthName(date.Month)} {date.Year}"
        });
    }
}

// Svenskt månadsnamn
private string GetMonthName(int month)
{
    return month switch
    {
        1 => "Januari", 2 => "Februari", 3 => "Mars",
        4 => "April", 5 => "Maj", 6 => "Juni",
        7 => "Juli", 8 => "Augusti", 9 => "September",
        10 => "Oktober", 11 => "November", 12 => "December",
        _ => ""
    };
}

// Nytt kommando
[RelayCommand]
private void OpenMonthSelector()
{
    selectedFilter = TimeFilter.SpecificMonth;
    isMonthSelectorVisible = true;
    
    if (selectedMonth == null && availableMonths.Count > 0)
        selectedMonth = availableMonths[0];
    
    RefreshStatistics();
}
```

### 4. **RestaurantManagerView.xaml**
Lagt till "Välj månad"-knapp och dropdown:

```xml
<!-- Välj Månad-knapp (Lila) -->
<Button Command="{Binding StatisticsViewModel.OpenMonthSelectorCommand}" 
        Width="130" Height="40"
        Background="#9b59b6">
    <StackPanel Orientation="Horizontal">
        <TextBlock Text="??" FontSize="16"/>
        <TextBlock Text="Välj månad" FontSize="14"/>
    </StackPanel>
</Button>

<!-- Månadsväljare (visas när "Välj månad" är aktivt) -->
<StackPanel Orientation="Horizontal" 
            Visibility="{Binding StatisticsViewModel.IsMonthSelectorVisible, 
                         Converter={StaticResource BooleanToVisibilityConverter}}">
    <TextBlock Text="Välj månad:" VerticalAlignment="Center"/>
    <ComboBox ItemsSource="{Binding StatisticsViewModel.AvailableMonths}"
              SelectedItem="{Binding StatisticsViewModel.SelectedMonth, Mode=TwoWay}"
              DisplayMemberPath="DisplayName"
              Width="200" Height="35"/>
</StackPanel>
```

### 5. **App.xaml**
Lagt till BooleanToVisibilityConverter:

```xml
<Application.Resources>
    <converters:BooleanToVisibilityConverter x:Key="BooleanToVisibilityConverter"/>
    <!-- ... andra resources -->
</Application.Resources>
```

---

## ?? UI Design

### **Ny knapp:**
| Knapp | Färg | Emoji | Funktion |
|-------|------|-------|----------|
| **Välj månad** | Lila (#9b59b6) | ?? | Öppnar dropdown med månader |

### **Dropdown:**
- Visar senaste 12 månaderna
- Format: "Januari 2025", "December 2024", etc.
- Svenska månadsnamn
- Auto-uppdaterar statistik när man väljer en månad

---

## ?? Hur det fungerar

### **Exempel 1: Välj Januari 2025**
```
1. Klicka "?? Välj månad"
2. Dropdown visas med:
   - Januari 2025
   - December 2024
   - November 2024
   - ...
3. Välj "Januari 2025"
4. Statistiken uppdateras automatiskt

Filter: Januari 2025
Startdatum: 2025-01-01
Slutdatum: 2025-01-31

Resultat: Alla bokningar från 1-31 januari 2025
```

### **Exempel 2: Jämför månader**
```
Scenario: Jämför December 2024 med Januari 2025

Steg 1: Välj "December 2024"
- Maria: 5 bokningar
- Oskar: 3 bokningar
- Totalt: 8 bokningar

Steg 2: Välj "Januari 2025"
- Maria: 2 bokningar
- Oskar: 2 bokningar
- Totalt: 4 bokningar

Analys: Minskning med 50% från december till januari
```

---

## ?? Användningsfall

### **För Restaurangchefen:**

1. **Månatlig rapport**
   - Klicka "Välj månad"
   - Välj innevarande månad
   - Se aktuell prestanda

2. **Jämföra månader**
   - Välj olika månader
   - Jämför personal-prestanda
   - Identifiera trender

3. **Säsongsjämförelser**
   - Välj samma månad förra året
   - Jämför år-över-år prestanda

4. **Snabböversikt**
   - "Alla" - Historisk data
   - "Senaste veckan" - Daglig uppföljning
   - "Senaste 30 dagarna" - Rullande månad
   - "Välj månad" - Specifik månadsanalys

---

## ?? Testa funktionen

### **Test 1: Välj specifik månad**
1. Logga in som restaurangchef
2. Klicka "?? Välj månad"
3. Dropdown visas
4. Välj "Januari 2025"
5. Statistiken uppdateras
6. Visar: "Visar: Januari 2025"

### **Test 2: Byt mellan månader**
1. Välj "Januari 2025" ? Se data
2. Välj "December 2024" från dropdown ? Data uppdateras
3. Välj "November 2024" ? Data uppdateras igen

### **Test 3: Byt filtertyp**
1. Välj "Januari 2025" (specifik månad)
2. Klicka "Senaste veckan" ? Dropdown försvinner
3. Klicka "Välj månad" igen ? Dropdown återkommer med senaste val

---

## ?? Tekniska detaljer

### **Datumhantering:**
```csharp
// För Januari 2025:
Startdatum: new DateOnly(2025, 1, 1)
Slutdatum: new DateOnly(2025, 1, 31)

// SQL-query blir:
WHERE Date >= '2025-01-01' AND Date <= '2025-01-31'
```

### **Dropdown-innehåll:**
```
Idag: 2025-01-15

Senaste 12 månaderna:
- Januari 2025 (nuvarande)
- December 2024
- November 2024
- Oktober 2024
- September 2024
- Augusti 2024
- Juli 2024
- Juni 2024
- Maj 2024
- April 2024
- Mars 2024
- Februari 2024
```

### **Auto-uppdatering:**
När användaren väljer en månad från dropdown:
1. `OnPropertyChanged` triggas
2. Kollar om `SelectedMonth` ändrades
3. Kollar om filter är `SpecificMonth`
4. Anropar `RefreshStatistics()`
5. Uppdaterar data automatiskt

---

## ? Sammanfattning

**Tidigare:**
- ? Kunde bara se "senaste 30 dagarna"
- ? Ingen möjlighet att välja specifik månad

**Nu:**
- ? Kan välja vilken månad som helst (senaste 12 månader)
- ? Svenska månadsnamn
- ? Auto-uppdatering när månad väljs
- ? Dropdown döljs/visas dynamiskt
- ? Behåller valt val när man återaktiverar

**Funktionen är komplett och redo att använda!** ??
