namespace EmployeePresentation
{
    /// <summary>
    /// Motsvarar App.ServiceProvider i EmployeePresentation/App.xaml.cs, som flera ViewModels
    /// använder för att hämta tjänster. Sätts i Program.cs.
    /// </summary>
    public static class App
    {
        public static IServiceProvider ServiceProvider { get; set; } = default!;
    }
}
