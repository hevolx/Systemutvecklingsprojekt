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

## Dependency Injection

Dependency injection (DI) är konfigurerat i [`EmployeePresentation/App.xaml.cs`](EmployeePresentation/App.xaml.cs) med hjälp av `Microsoft.Extensions.DependencyInjection` och `Microsoft.Extensions.Hosting`.

### Registrerade tjänster

| Kategori | Livscykel | Exempel |
|---|---|---|
| `RestoNationContext` (EF Core) | Singleton | En databaskontext för hela appen |
| `IUnitOfWork` | Singleton | Hanterar transaktioner och repositories |
| Controllers (`ILoginController` m.fl.) | Singleton | 12 controllers för affärslogik |
| Services (`INavigationService` m.fl.) | Singleton | Applikationsspecifika tjänster |
| `IInactivityService` | Transient | Ny instans per ViewModel |
| `SessionManagerService` | Singleton | Håller reda på inloggad användare |
| `LoginViewModel` | Transient | Ny instans per fönster |

### Åtkomst till DI-containern

```csharp
// Hämta en tjänst från containern
var service = App.ServiceProvider.GetRequiredService<IMyService>();
```

## Retrospectives

1. [Datamodellering](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=156955 "Retrospective 1")
2. [Datamodellering, fort](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=156953 "Retrospective 2")
3. [Affärslogik](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=156951 "Retrospective 3")
4. [Gränssnitt och helhet](https://github.com/users/hevolx/projects/5/views/1?pane=info&statusUpdateId=162383 "Retrospective 4")