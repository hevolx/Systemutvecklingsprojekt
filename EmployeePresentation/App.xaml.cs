using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using EmployeePresentation.Services;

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

        protected override async void OnExit(ExitEventArgs e)
        {
            using (_host)
            {
                await _host.StopAsync();
            }
            base.OnExit(e);
        }
    }
}
