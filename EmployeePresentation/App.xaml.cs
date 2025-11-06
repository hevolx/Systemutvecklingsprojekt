using Businesslayer.Controller;
using Businesslayer.Controller.Interfaces;
using Datalayer;
using Datalayer.Repositories.Interfaces;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.ViewModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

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
					// Database Context (Singleton - en instans för hela appen)
					services.AddSingleton<RestoNationContext>();

					// Unit of Work (Singleton - hanterar transaktioner och skapar repositories)
					services.AddSingleton<IUnitOfWork, UnitOfWork>();

					// Controllers (Singleton - business logic)
					services.AddSingleton<ILoginController, LoginController>();
					services.AddSingleton<IEmployeeController, EmployeeController>();
					services.AddSingleton<ICustomerController, CustomerController>();
					services.AddSingleton<IBookingController, BookingController>();
					services.AddSingleton<ITableController, TableController>();
					services.AddSingleton<IRestaurantController, RestaurantController>();
					services.AddSingleton<IRegionController, RegionController>();
					services.AddSingleton<IMenuItemController, MenuItemController>();
					services.AddSingleton<IOrderController, OrderController>();
					services.AddSingleton<ILoggingController, LoggingController>();
					services.AddSingleton<IStatisticsController, StatisticsController>();
					services.AddSingleton<IRestaurantMenuItemController, RestaurantMenuItemController>();

					// Services (Singleton - applikationsspecifika services)
					services.AddSingleton<IDataLoaderService, DataLoaderService>();
					services.AddSingleton<INavigationService, NavigationService>();
					services.AddSingleton<IMessageService, MessageService>();
					services.AddSingleton<IBookingService, BookingService>();
					services.AddSingleton<ICustomerService, CustomerService>();
					services.AddSingleton<IDialogService, DialogService>();
					services.AddSingleton<IEmailService, EmailService>();
					services.AddSingleton<IChartBuilderService, ChartBuilderService>();
					services.AddSingleton<IStatisticsPDFService, StatisticsPDFService>();
					services.AddSingleton<IKitchenOrderPDFService, KitchenOrderPDFService>();
					services.AddSingleton<IStatisticsSchedulerService, StatisticsSchedulerService>();
					services.AddSingleton<ITransactionExportService, TransactionExportService>();
					services.AddSingleton<ICustomerExportService, CustomerExportService>();

					// Inactivity Service (Transient - varje ViewModel får sin egen instans)
					services.AddTransient<IInactivityService>(provider => 
						new InactivityService(
							inactivityTimeout: TimeSpan.FromMinutes(2),
							gracePeriod: TimeSpan.FromSeconds(10)));

					// Session Management (Singleton - håller reda på inloggad användare)
					services.AddSingleton<SessionManagerService>();

                    // ViewModels (Transient - nya instanser för varje fönster)
                    services.AddTransient<LoginViewModel>();
                })
				.Build();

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
				using (_host)
				{
					await _host.StopAsync();
				}

				Dispatcher?.InvokeShutdown();
				base.OnExit(e);
				await Task.Delay(100);
				Environment.Exit(0);
			}
			catch
			{
				Environment.Exit(0);
			}
		}
	}
}
