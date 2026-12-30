using Businesslayer.Controller;
using Businesslayer.Controller.Interfaces;
using Datalayer;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.ViewModel;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using System.Globalization;
using WebGUI;
using WebGUI.Data;
using WebGUI.Services;

// C#-koden formaterar med systemets språk (svenska på restaurangens datorer).
// XAML-bindningar formaterar däremot med en-US; se Fmt.Wpf.
CultureInfo culture = CultureInfo.GetCultureInfo("sv-SE");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;
CultureInfo.CurrentCulture = culture;
CultureInfo.CurrentUICulture = culture;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Samma registreringar som EmployeePresentation/App.xaml.cs, med webbversioner av de
// tjänster som är bundna till Windows (fönster, filer, e-post, PDF)
var services = builder.Services;
services.AddSingleton<RestoNationContext>();
services.AddSingleton<IUnitOfWork, UnitOfWork>();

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
services.AddSingleton<ITransactionExportService, DownloadingTransactionExportService>();
services.AddSingleton<ICustomerExportService, DownloadingCustomerExportService>();

services.AddTransient<IInactivityService>(provider =>
    new InactivityService(
        inactivityTimeout: TimeSpan.FromMinutes(2),
        gracePeriod: TimeSpan.FromSeconds(10)));

services.AddSingleton<SessionManagerService>();
services.AddTransient<LoginViewModel>();

var host = builder.Build();
EmployeePresentation.App.ServiceProvider = host.Services;

var js = (IJSInProcessRuntime)host.Services.GetRequiredService<IJSRuntime>();
Browser.Js = js;
js.InvokeVoid("restonation.trackActivity");
// Lösenordshashning i JavaScript: samma PBKDF2 som WPF men utan ~40 s väntan vid inloggning
Entities.Model.Employee.DeriveKey = (plain, salt, iterations, length) =>
    js.Invoke<byte[]>("restonation.pbkdf2", plain, salt, iterations, length);

// SQLite i webbläsaren i stället för skolans SQL Server
await WebDatabase.InitializeAsync(js);

await host.RunAsync();
