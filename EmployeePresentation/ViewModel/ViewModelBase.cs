using CommunityToolkit.Mvvm.ComponentModel;
using EmployeePresentation.Services;
using System.ComponentModel;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Är en basklass för alla viewmodels och ger stöd för att hantera propertychanged event.
    /// Vi gör klassen abstrakt eftersom att den aldrig ska instaniserar
    /// </summary>
    public abstract partial class ViewModelBase : ObservableObject
    {
        private readonly NavigationService? _navigationService;
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string property)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
