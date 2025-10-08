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
        public App()
        {
        }
    }
}
