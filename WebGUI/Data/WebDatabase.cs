using Datalayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.JSInterop;

namespace WebGUI.Data
{
    /// <summary>
    /// Ersätter skolans SQL Server med SQLite i webbläsaren. Databasen skapas från samma
    /// modell (RestoNationContext med HasData) och sparas i webbläsarens IndexedDB efter
    /// varje SaveChanges, så att bokningar och beställningar finns kvar vid nästa besök.
    /// Lägg till ?reset i adressen för att börja om med demodata.
    /// </summary>
    public static class WebDatabase
    {
        private const string DbPath = "/restonation.db";

        // Höj när modellen ändras, så att gamla sparade databaser byts ut
        private const string SchemaVersion = "1";

        private static IJSInProcessRuntime _js = default!;
        private static System.Threading.Timer? _persistTimer;

        public static async Task InitializeAsync(IJSInProcessRuntime js)
        {
            _js = js;

            byte[]? saved = await js.InvokeAsync<byte[]?>("restonation.db.load", SchemaVersion);
            if (saved is { Length: > 0 })
            {
                File.WriteAllBytes(DbPath, saved);
            }

            RestoNationContext.Configure = options =>
            {
                options
                    .UseSqlite($"Data Source={DbPath};Pooling=False")
                    .AddInterceptors(PersistInterceptor.Instance);
                ((IDbContextOptionsBuilderInfrastructure)options).AddOrUpdateExtension(new TimeOnlyTranslationExtension());
            };

            // SQLite saknar decimal och kan inte summera eller sortera på den; REAL räcker här
            RestoNationContext.ConfigureConventionsHook = conventions =>
                conventions.Properties<decimal>().HaveConversion<double>();

            using var context = new RestoNationContext();
            if (context.Database.EnsureCreated())
            {
                DemoData.Seed(context);
                PersistNow();
            }
        }

        /// <summary>Sparar databasfilen strax efter en ändring (samlar ihop flera SaveChanges).</summary>
        public static void SchedulePersist()
        {
            _persistTimer ??= new System.Threading.Timer(_ => PersistNow());
            _persistTimer.Change(300, Timeout.Infinite);
        }

        private static void PersistNow()
        {
            try
            {
                _js.InvokeVoid("restonation.db.save", SchemaVersion, File.ReadAllBytes(DbPath));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Kunde inte spara databasen i webbläsaren: {ex.Message}");
            }
        }

        private sealed class PersistInterceptor : SaveChangesInterceptor
        {
            public static readonly PersistInterceptor Instance = new();

            public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
            {
                SchedulePersist();
                return result;
            }

            public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
            {
                SchedulePersist();
                return ValueTask.FromResult(result);
            }
        }
    }
}
