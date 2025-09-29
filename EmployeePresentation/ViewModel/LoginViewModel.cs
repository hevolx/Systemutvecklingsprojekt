using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using EmployeePresentation.Services;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System.Security;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class LoginViewModel : NavigationViewModel
    {
        #region "Controller"
        //private readonly IFileDialogService _fileDialogService;
        private readonly DataLoaderService _dataLoaderService;
        private readonly NavigationService _navigationService;
        private readonly MessageService _messageService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private string employeeId = string.Empty;

        public SecureString SecurePassword { private get; set; }

        //[ObservableProperty]
        //private bool isWelcomeMode = true;

        [ObservableProperty]
        private string windowTitle = "Login";


        //[ObservableProperty]
        //private BitmapImage memberImageSource;
        #endregion

        #region "Constructor"
        public LoginViewModel()
        {
            // Services
            _dataLoaderService = new DataLoaderService();
            _navigationService = new NavigationService();
            _messageService = new MessageService();

            // Initialisera
            /* RegisterMember = new Employee
             {
                 FirstName = string.Empty,
                 LastName = string.Empty,
                 Password = string.Empty,
                 PhoneNumber = string.Empty,
                 Email = string.Empty
             };*/
        }
        #endregion

        #region "Commands"
        /// <summary>
        /// Log in metod som autentiserar användare mot databasen
        /// </summary>
        [RelayCommand]
        private void Login()
        {
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                _messageService.ShowErrorMessage("Anställningsnummer saknas.");
                return;
            }

            if (!int.TryParse(employeeId, out var parsedEmployeeId))
            {
                _messageService.ShowErrorMessage("Anställningsnummer måste vara ett tal.");
                return;
            }

            if (SecurePassword == null || SecurePassword.Length == 0)
            {
                _messageService.ShowErrorMessage("Lösenord saknas.");
                return;
            }

            Employee? authenticatedEmployee =
                _dataLoaderService._loginController.AuthenticateUser(parsedEmployeeId, SecurePassword);

            if (authenticatedEmployee is Employee employee)
            {
                SessionManagerService.Instance.CurrentUser = employee;
                _messageService.ShowSuccessMessage($"Logged in successfully as {employee.FullName}");
                _navigationService.NavigateToEmployeeMenu();
            }
            else
            {
                _messageService.ShowErrorMessage("Fel anställningsnummer eller lösenord.");
            }
        }


        //[RelayCommand]
        //private void BackToWelcome()
        //{
        //    IsWelcomeMode = true;
        //    IsLoginMode = false;
        //    IsRegisterMode = false;
        //    WindowTitle = "VOLUME UP YOUR BODY GOALS";
        //    ClearFields();
        //}

        //[RelayCommand]
        //private void CancelRegister()
        //{
        //    BackToWelcome();
        //}

        #endregion
    }
}
