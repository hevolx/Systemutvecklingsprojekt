using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;

namespace EmployeePresentation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// Konfigurerar Dependency Injection container för applikationen
    /// </summary>
    public partial class App : Application
    {
        private readonly IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Registrera services som Singleton
                    services.AddSingleton<IBookingService, BookingService>();
                    services.AddSingleton<DataLoaderService>();
                    services.AddSingleton<MessageService>();

                })
                .Build();

            // VIKTIGT: Lyssna på applikationsstängning för att dispose alla ViewModels
            this.Exit += OnApplicationExit;
        }

        /// <summary>
        /// Service Provider för att hämta services från DI-containern
        /// </summary>
        public static IServiceProvider ServiceProvider => ((App)Current)._host.Services;

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();
            base.OnStartup(e);
        }

        /// <summary>
        /// Anropas när applikationen stängs
        /// Dispose:ar alla ViewModels för att stoppa timers
        /// </summary>
        private void OnApplicationExit(object sender, ExitEventArgs e)
        {
            try
            {
                // Dispose alla öppna ViewModels
                var allWindows = this.Windows.OfType<Window>().ToList();
                foreach (var window in allWindows)
                {
                    try
                    {
                        if (window.DataContext is IDisposable disposableViewModel)
                        {
                            disposableViewModel.Dispose();
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error disposing ViewModel on exit: {ex.Message}");
                    }
                }

                // VIKTIGT: Tvinga Dispatcher att stänga av alla timers
                if (Dispatcher != null)
                {
                    Dispatcher.InvokeShutdown();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnApplicationExit: {ex.Message}");
            }
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            try
            {
                // Stoppa DI Host
                using (_host)
                {
                    await _host.StopAsync();
                }

                // KRITISK FIX: Tvinga alla Dispatcher-timers att stoppas
                Dispatcher?.InvokeShutdown();

                base.OnExit(e);

                // SISTA UTVÄGEN: Om vi fortfarande har zombie-processer, döda dem
                await Task.Delay(100); // Ge Dispatcher tid att stänga av
                
                // Tvinga processen att avslutas
                Environment.Exit(0);
            }
            catch
            {
                // Om något går fel, tvinga avslut ändå
                Environment.Exit(0);
            }
        }
    }
}
