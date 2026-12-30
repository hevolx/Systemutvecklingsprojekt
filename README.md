> **Om webbversionen (WebGUI):** Webbläsarversionen konverterades i efterhand med hjälp av AI, enbart för att projektet ska kunna visas i en portfolio. Den var **inte** en del av kursuppgiften. Den ursprungliga koden finns oförändrad på grenen [`main`](https://github.com/hevolx/Systemutvecklingsprojekt/tree/main); grenen `web` innehåller portfolioversionen.
>
> WebGUI är ett Blazor WebAssembly-projekt som länkar in samma ViewModels och tjänster som EmployeePresentation. Skolans SQL Server ersätts av SQLite i webbläsaren (sparas i IndexedDB mellan besök, lägg till `?reset` i adressen för att återställa demodata). E-post simuleras och PDF:er visas som utskriftsvy. Alla demoanvändare har lösenordet `demo123`: anställningsnummer 1–3 restaurangchef, 4–5 servitör, 6 admin.
>
> Kör lokalt: `dotnet workload install wasm-tools` och sedan `dotnet run --project WebGUI`. Netlify bygger med `netlify.toml` och `netlify-build.sh` och publicerar `out/wwwroot`.

# Beställare av system

### RestoNation

## Konsultgrupp (_DevTeam 8_)

### Bestående av

1. Sam Airey (_Testansvarig_), S2308793@student.hb.se
2. Adrian Buchholz (_Databasansvarig_), S2306770@student.hb.se
3. Malin Carlander Borgström (_Scrum Master_), s2306634@student.hb.se
4. Love Holmgren (_Kodansvarig_), S2307702@student.hb.se
5. Elsa Rudmyr (_UI/UX expert_), S2306434@student.hb.se
6. Samim Khushal (_Inhyrd konsultkodare_), S200107@student.hb.se

### Datum för överlämning (_2025-11-07_)

#### Version: 1.0

## Retrospectives

1. [Datamodellering](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=156955 "Retrospective 1")
2. [Datamodellering, fort](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=156953 "Retrospective 2")
3. [Affärslogik](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=156951 "Retrospective 3")
4. [Gränssnitt och helhet](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=162383 "Retrospective 4")