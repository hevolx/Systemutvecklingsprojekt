# RestoNation – bokning och försäljning

Ett internt system för restaurangkedjan RestoNation, byggt som skrivbordsapplikation i WPF med en SQL Server-databas. Med systemet kan servitörer boka bord, ta emot beställningar och skicka bongar till köket. De kan också hantera kunder och lojalitetspoäng. Restaurangchefer följer försäljningen i statistikvyer och PDF-rapporter, och administratörer hanterar menyer, personal och kunder. Projektet togs fram av konsultgruppen DevTeam 8 som en kursuppgift i systemutveckling.

> **Om webbversionen (WebGUI):** Webbläsarversionen konverterades i efterhand med hjälp av AI, enbart för att projektet ska kunna visas i en portfolio. Den var **inte** en del av kursuppgiften. Den ursprungliga koden finns oförändrad på grenen [`main`](https://github.com/hevolx/Systemutvecklingsprojekt/tree/main), och grenen `web` innehåller portfolioversionen.
>
> WebGUI är ett Blazor WebAssembly-projekt som använder samma ViewModels och tjänster som EmployeePresentation. Skolans SQL Server ersätts av SQLite i webbläsaren. Databasen sparas i IndexedDB mellan besöken, och lägger man till `?reset` i adressen återställs demodatan. E-post simuleras, och PDF:er visas som utskriftsvy.

## Motivation

RestoNation bokar i dag bord manuellt med lappar och Excel, vilket ger risk för dubbelbokningar och andra misstag. Beställningar skrivs på block och lämnas till köket på papper, och lojalitetsprogrammet bygger på stämpelkort av papper. Kunden ville ha ett gemensamt IT-system för alla restauranger med följande mål:

- Bokning är den mest kritiska funktionen och prioriteras före till exempel lojalitetspoäng.
- Inloggningen ska vara snabb och säker, och byten mellan servitörer får inte fördröja inmatningen av beställningar.
- Restaurangchefer och ledning ska få statistik med diagram och trender, inte bara siffror.
- Systemet ska förberedas för onlinebokning, en kassamodul och lagerhantering i version 2.

Kraven kommer från kundens förfrågningsunderlag och två kundmöten (se `Kundmöte-1.pdf` och `Kundmöte-2.pdf`).

## Funktioner

**Servitör**

- Bordskarta med status för varje bord: ledigt, bokat, aktivt och betalt.
- Bordsbokning i tvåtimmarsslottar från kl. 16:00, upp till tre månader framåt, med textfält för specialkost och andra önskemål.
- Bokning på en annan restaurang, till exempel när den egna är fullbokad.
- Avhämtning och utkörning (catering) som kan beställas hela dagen.
- Beställningar per bord. När en beställning registreras skapas en PDF-bong till köket.
- Kvitto och markering av betalning, med registrering av dricks per servitör.
- Kundregister med lojalitetsprogrammet Brons, Silver (40 p) och Guld (75 p). Lunch och avhämtning ger 10 poäng och middag 15. Stämplar från gamla papperskort kan matas in manuellt och ger 10 poäng per stämpel.

**Restaurangchef**

- Statistik över den egna restaurangen per vecka eller månad: bokningar, bord och gäster per anställd, samt mest och minst sålda rätter med mat och alkohol separerat.
- Diagram och trender (OxyPlot).
- Statistik som PDF som mejlas automatiskt kl. 15:00, 20:00 och 23:00.

**Admin**

- Hantering av menyer, restaurangspecifika rätter, personal och kunder.
- Export av kundlistor som CSV till marknadsavdelningen, med namn, e-post, lojalitetsnivå, region och hemmarestaurang.
- Bokföringsfil med dagssummor.

**Gemensamt**

- Egen inloggning med anställningsnummer och lösenord. Lösenorden hashas med PBKDF2-SHA256 och salt.
- Rollbaserade vyer för servitör, restaurangchef och admin.
- Hemmarestaurang som förval vid inloggning.
- Automatisk utloggning efter två minuters inaktivitet.
- Loggning av ändringar i systemet med datum, anställd, modul och händelse.

## Teknik och ramverk

**Byggt med:**

- C# på .NET 8 (`net8.0`; `net8.0-windows` för WPF-klienten)
- WPF med MVVM via CommunityToolkit.Mvvm 8.4.0
- Entity Framework Core 9.0.9 med SQL Server
- Microsoft.Extensions.DependencyInjection och Hosting 9.0.9
- QuestPDF 2024.12.3 för bongar och statistikrapporter
- OxyPlot.Wpf 2.2.0 för diagram
- MailKit 4.14.0 och SMTP för e-post
- *Webbversionen:* Blazor WebAssembly 8.0.11, EF Core SQLite 9.0.9 och OxyPlot.Core 2.2.0, publicerad på Netlify

## Arkitektur och inloggningsflöde

Lösningen är uppdelad i lager:

| Projekt | Ansvar |
| --- | --- |
| `Entities` | Domänmodeller (anställda, kunder, bokningar, bord, ordrar, menyer m.m.) |
| `Datalayer` | `RestoNationContext` (EF Core), repositories, Unit of Work och migrationer |
| `Businesslayer` | Controllers med affärslogik (inloggning, bokning, statistik, personal) |
| `EmployeePresentation` | WPF-klienten: vyer (XAML), ViewModels och tjänster (PDF, e-post, export, schemaläggning) |
| `WebGUI` | Webbversionen: Blazor-komponenter som återanvänder ViewModels och tjänster från `EmployeePresentation` |

```mermaid
sequenceDiagram
    actor Anställd
    participant VM as LoginViewModel
    participant DL as DataLoaderService
    participant LC as LoginController
    participant DB as Databas (EF Core)
    participant Nav as NavigationService

    Anställd->>VM: Anställningsnummer, lösenord, restaurang
    VM->>DL: AuthenticateUser(id, lösenord)
    DL->>LC: AuthenticateUser(id, lösenord)
    LC->>DB: Hämta anställd
    DB-->>LC: Employee (hash + salt)
    LC->>LC: VerifyPassword (PBKDF2)
    LC-->>VM: Employee eller null
    VM->>VM: SessionManagerService.CurrentUser = anställd
    alt Servitör
        VM->>Nav: NavigateToWaiterView()
    else Restaurangchef
        VM->>Nav: Restaurangchefsvy
    else Admin
        VM->>Nav: Adminvy
    end
```

## Kodstil

- Inga linters eller formateringsverktyg (till exempel `.editorconfig`) är konfigurerade.
- Koden följer MVVM: vyerna innehåller ingen affärslogik, och ViewModels pratar med controllers via tjänster.
- Kommentarer och användargränssnitt är på svenska. Gränssnittet följer RestoNations grafiska profil (`grafisk-profil.md`), och avvikelser av hänsyn till kontrast och användbarhet dokumenteras.

## Installation

### WPF-klienten (Windows)

1. Klona repot och checka ut grenen `main` (originalversionen):
   ```bash
   git clone https://github.com/hevolx/Systemutvecklingsprojekt.git
   cd Systemutvecklingsprojekt
   git checkout main
   ```
2. Installera .NET 8 SDK.
3. Ange anslutningssträngen till din SQL Server i `Datalayer/RestoNationContext.cs` (`OnConfiguring`).
4. Skapa databasen med migrationerna:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update --project Datalayer --startup-project EmployeePresentation
   ```
5. Ange SMTP-uppgifter i `EmployeePresentation/Services/EmailService.cs` om e-post ska skickas.
6. Starta applikationen:
   ```bash
   dotnet run --project EmployeePresentation
   ```

### Webbversionen (alla plattformar)

1. Checka ut grenen `web`.
2. Installera .NET 8 SDK och WebAssembly-verktygen:
   ```bash
   dotnet workload install wasm-tools
   ```
3. Starta utvecklingsservern:
   ```bash
   dotnet run --project WebGUI
   ```
4. Netlify bygger med `netlify.toml` och `netlify-build.sh` och publicerar `out/wwwroot`. Release-bygget AOT-kompileras, vilket tar några minuter men gör sidan mycket snabbare.

## Användningsexempel

Demodatan i webbversionen har följande användare, alla med lösenordet `demo123`:

| Anställningsnummer | Roll |
| --- | --- |
| 1–3 | Restaurangchef |
| 4–5 | Servitör |
| 6 | Admin |

Ett typiskt flöde för en servitör:

1. Logga in med anställningsnummer 4 och välj region och restaurang.
2. Välj ett datum och en tidsslot i bokningspanelen och klicka på ett ledigt bord.
3. Sök upp eller registrera kunden och spara bokningen.
4. När gästerna kommer, öppna bordet och registrera beställningen. En PDF-bong skapas till köket.
5. Skriv ut kvittot och markera bordet som betalt. Kunden får lojalitetspoäng.

En restaurangchef loggar in med nummer 1 och väljer vecka eller månad i statistikvyn. En admin loggar in med nummer 6 och hanterar menyer, personal och kunder.

## Beställare

RestoNation

## Konsultgrupp (DevTeam 8)

1. Sam Airey (_Testansvarig_), S2308793@student.hb.se
2. Adrian Buchholz (_Databasansvarig_), S2306770@student.hb.se
3. Malin Carlander Borgström (_Scrum Master_), s2306634@student.hb.se
4. Love Holmgren (_Kodansvarig_), S2307702@student.hb.se
5. Elsa Rudmyr (_UI/UX expert_), S2306434@student.hb.se
6. Samim Khushal (_Inhyrd konsultkodare_), S200107@student.hb.se

**Datum för överlämning:** 2025-11-07 · **Version:** 1.0

## Retrospectives

1. [Datamodellering](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=156955 "Retrospective 1")
2. [Datamodellering, fort](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=156953 "Retrospective 2")
3. [Affärslogik](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=156951 "Retrospective 3")
4. [Gränssnitt och helhet](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=162383 "Retrospective 4")
