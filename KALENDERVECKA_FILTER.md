# KALENDERVECKA: Ändrat "Senaste veckan" till kalendervecka

## ? Ändring implementerad!

"Senaste veckan"-filtret visar nu bokningar från den **senaste kalenderveckan (måndag-söndag)** istället för de senaste 7 dagarna!

---

## ?? Vad som ändrades

### **FÖRE (Senaste 7 dagarna - Rullande):**
```csharp
if (filter == TimeFilter.Week)
{
    return (today.AddDays(-7), null);  // ? Rullande 7 dagar
}
```

**Exempel (Idag: 2025-01-06, Måndag):**
- Startdatum: 2024-12-30 (måndag)
- Slutdatum: Inget (alla bokningar framåt)
- Visar: Bokningar från 2024-12-30 och framåt

**Problem:**
- Visar inte en komplett vecka
- Inkluderar även framtida bokningar
- Svårt att jämföra veckor

---

### **EFTER (Senaste kalenderveckan - Måndag-Söndag):**
```csharp
if (filter == TimeFilter.Week)
{
    // Beräkna senaste kalenderveckan (måndag-söndag)
    var dayOfWeek = today.DayOfWeek;
    
    // Beräkna hur många dagar tillbaka till föregående måndag
    int daysToMonday = dayOfWeek == DayOfWeek.Sunday 
        ? 6  // Om söndag, gå tillbaka 6 dagar till måndag
        : (int)dayOfWeek - 1;  // Annars, gå tillbaka till senaste måndag
    
    var lastMonday = today.AddDays(-daysToMonday - 7);  // Föregående veckas måndag
    var lastSunday = lastMonday.AddDays(6);  // Föregående veckas söndag
    
    return (lastMonday, lastSunday);
}
```

**Exempel (Idag: 2025-01-06, Måndag):**
- Startdatum: 2024-12-30 (måndag)
- Slutdatum: 2025-01-05 (söndag)
- Visar: Bokningar från **vecka 1** (30 dec - 5 jan)

---

## ??? Exempel på hur det fungerar

### **Scenario 1: Idag är Måndag (2025-01-06)**
```
Nuvarande vecka (pågående):
Mån 06 Jan ? Vi är här
Tis 07 Jan
Ons 08 Jan
Thu 09 Jan
Fre 10 Jan
Lör 11 Jan
Sön 12 Jan

Senaste veckan (visas):
Mån 30 Dec  ? Startdatum
Tis 31 Dec
Ons 01 Jan
Thu 02 Jan
Fre 03 Jan
Lör 04 Jan
Sön 05 Jan  ? Slutdatum

Resultat: Visar bokningar från 2024-12-30 till 2025-01-05
```

### **Scenario 2: Idag är Onsdag (2025-01-08)**
```
Nuvarande vecka (pågående):
Mån 06 Jan
Tis 07 Jan
Ons 08 Jan ? Vi är här
Thu 09 Jan
Fre 10 Jan
Lör 11 Jan
Sön 12 Jan

Senaste veckan (visas):
Mån 30 Dec  ? Startdatum
Tis 31 Dec
Ons 01 Jan
Thu 02 Jan
Fre 03 Jan
Lör 04 Jan
Sön 05 Jan  ? Slutdatum

Resultat: Visar bokningar från 2024-12-30 till 2025-01-05
```

### **Scenario 3: Idag är Söndag (2025-01-12)**
```
Nuvarande vecka (pågående):
Mån 06 Jan
Tis 07 Jan
Ons 08 Jan
Thu 09 Jan
Fre 10 Jan
Lör 11 Jan
Sön 12 Jan ? Vi är här

Senaste veckan (visas):
Mån 30 Dec  ? Startdatum
Tis 31 Dec
Ons 01 Jan
Thu 02 Jan
Fre 03 Jan
Lör 04 Jan
Sön 05 Jan  ? Slutdatum

Resultat: Visar bokningar från 2024-12-30 till 2025-01-05
```

---

## ?? Teknisk förklaring

### **Beräkning av föregående veckas måndag:**
```csharp
var dayOfWeek = today.DayOfWeek;

// Beräkna dagar tillbaka till denna veckans måndag
int daysToMonday = dayOfWeek == DayOfWeek.Sunday 
    ? 6  // Söndag = 0 i .NET, men vi vill 6 dagar tillbaka
    : (int)dayOfWeek - 1;  // Måndag = 1, Tisdag = 2, osv.

// Gå ytterligare 7 dagar tillbaka för att få FÖREGÅENDE veckas måndag
var lastMonday = today.AddDays(-daysToMonday - 7);
```

### **DayOfWeek enum i .NET:**
```csharp
Sunday    = 0  // Speciellt case
Monday    = 1
Tuesday   = 2
Wednesday = 3
Thursday  = 4
Friday    = 5
Saturday  = 6
```

### **Exempel-beräkningar:**

**Idag: Måndag (2025-01-06)**
```
dayOfWeek = Monday (1)
daysToMonday = 1 - 1 = 0
lastMonday = 2025-01-06 - 0 - 7 = 2024-12-30 ?
lastSunday = 2024-12-30 + 6 = 2025-01-05 ?
```

**Idag: Onsdag (2025-01-08)**
```
dayOfWeek = Wednesday (3)
daysToMonday = 3 - 1 = 2
lastMonday = 2025-01-08 - 2 - 7 = 2024-12-30 ?
lastSunday = 2024-12-30 + 6 = 2025-01-05 ?
```

**Idag: Söndag (2025-01-12)**
```
dayOfWeek = Sunday (0)
daysToMonday = 6 (specialfall)
lastMonday = 2025-01-12 - 6 - 7 = 2024-12-30 ?
lastSunday = 2024-12-30 + 6 = 2025-01-05 ?
```

---

## ?? Fördelar

| Före (7 dagar) | Efter (Kalendervecka) |
|----------------|----------------------|
| Rullande period | Fast veckoperiod |
| Inkluderar framtida bokningar | Endast avslutad vecka |
| Svårt att jämföra | Lätt att jämföra veckor |
| Datum varierar dagligen | Konsekvent måndag-söndag |

---

## ?? Användningsfall

### **Use Case 1: Måndagsmöte**
```
"Hur många bokningar hade vi förra veckan?"
? Klicka "Senaste veckan"
? Visar exakt måndag-söndag från föregående vecka
? Enkelt att rapportera och jämföra
```

### **Use Case 2: Jämföra veckor**
```
Vecka 52 (2024): 8 bokningar
Vecka 1 (2025): 4 bokningar
? Tydlig minskning efter nyår
```

### **Use Case 3: Veckoutvärdering**
```
"Maria gjorde 3 bokningar förra veckan"
"Oskar gjorde 1 bokning förra veckan"
? Exakt data för hela veckan, inga gissningar
```

---

## ?? Testa funktionen

### **Test 1: Välj "Senaste veckan" på en måndag**
```
1. Logga in som restaurangchef
2. Klicka "?? Senaste veckan"
3. Kontrollera att:
   - "Visar: Senaste veckan" visas
   - Bokningar från föregående måndag-söndag visas
   - Totalt antal bokningar är korrekt för hela veckan
```

### **Test 2: Välj "Senaste veckan" mitt i veckan**
```
1. Logga in på t.ex. en onsdag
2. Klicka "?? Senaste veckan"
3. Kontrollera att:
   - Samma vecka visas som på måndag
   - Konsekvent resultat oavsett vilken dag du är på
```

### **Test 3: Jämför med "Alla bokningar"**
```
1. Klicka "Alla bokningar" ? Se totalt antal
2. Klicka "Senaste veckan" ? Se färre bokningar
3. Klicka "Alla bokningar" igen ? Se att totalen stämmer
```

---

## ?? Jämförelse med andra filter

| Filter | Period | Typ |
|--------|--------|-----|
| **Alla** | Alla bokningar | Ingen begränsning |
| **Senaste veckan** | Föregående måndag-söndag | Fast veckoperiod |
| **Senaste 30 dagar** | 30 dagar tillbaka | Rullande period |
| **Specifik månad** | T.ex. Januari 2025 | Fast månadsperiod |

---

## ? Sammanfattning

**Ändring:** "Senaste veckan" visar nu föregående kalendervecka (måndag-söndag)  
**Före:** Rullande 7 dagar tillbaka  
**Efter:** Fast veckoperiod (måndag-söndag)  
**Fördel:** ? Enklare att jämföra veckor, tydligare rapportering  
**Teknisk:** ? Beräknar korrekt måndag oavsett vilken veckodag du är på

**Perfekt för veckoutvärdering och rapportering!** ??
