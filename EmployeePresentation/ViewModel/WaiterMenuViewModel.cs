using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using EmployeePresentation.Services;
using System.Windows.Media.Imaging;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class WaiterMenuViewModel : NavigationViewModel

    {
        #region "Controller"
        private readonly IMessageService _messageService;
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private string windowTitle = "VOLUME UP YOUR BODY GOALS";
        #endregion

        #region "Constructor"
        public WaiterMenuViewModel()
        {
            // Services
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();
        }
        #endregion

        #region "Commands"
        #endregion
    }
}
