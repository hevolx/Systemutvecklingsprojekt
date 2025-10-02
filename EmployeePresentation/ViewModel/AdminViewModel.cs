using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using EmployeePresentation.Services;
using System.Windows.Media.Imaging;
using Entities.Model.Employees;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class AdminViewModel : NavigationViewModel

    {
        #region "Controller"
        private readonly IMessageService _messageService;
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private string windowTitle;

        [ObservableProperty]
        private Admin? admin;
        #endregion

        #region "Constructor"
        public AdminViewModel()
        {
            // Services
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();
        }

        public AdminViewModel(Admin? admin) 
            : this()
        {
            Admin = admin;
            if (Admin != null)
            {
                WindowTitle = $"Välkommen {Admin.FullName} till din adminvy";
            }
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void LogoutCommand()
        {
            _navigationService.LogOut();
        }   
        #endregion
    }
}
