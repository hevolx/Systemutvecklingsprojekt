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
    public partial class VDViewModel : NavigationViewModel

    {
        #region "Controller"
        private readonly IMessageService _messageService;
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private string windowTitle;

        [ObservableProperty]
        private VD? vD;
        #endregion

        #region "Constructor"
        public VDViewModel()
        {
            // Services
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();
        }

        public VDViewModel(VD? vD)
           : this()
        {
            VD = vD;
            if (VD != null)
            {
                WindowTitle = $"Välkommen till VD-vyn, {VD?.FullName}";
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
