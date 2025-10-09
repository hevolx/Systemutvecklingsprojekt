using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using Entities.Model.Employees;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using static CommunityToolkit.Mvvm.ComponentModel.__Internals.__TaskExtensions.TaskAwaitableWithoutEndValidation;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class AdminViewModel : NavigationViewModel

    {
        public ObservableCollection<Waiter> Waiters { get; } = new();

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

        // Fields for the new waiter (no DTO – straight from VM)
        [ObservableProperty] private string? newWaiterFirstName;
        [ObservableProperty] private string? newWaiterLastName;
        [ObservableProperty] private string? newWaiterEmail;
        [ObservableProperty] private string? newWaiterPhone;
        [ObservableProperty] private int newWaiterRestaurantId;

        [RelayCommand]
        private void ShowAdd()
        {
            IsAddVisible = true;
            IsListVisible = false;
        }

        [RelayCommand]
        private void ShowList()
        {
            IsAddVisible = false;
            IsListVisible = true;
        }

        // optional: hide everything (back to just menu)
        [RelayCommand]
        private void ShowMenu()
        {
            IsAddVisible = false;
            IsListVisible = false;
        }

        [ObservableProperty] private bool isAddVisible;
        [ObservableProperty] private bool isListVisible;

        [ObservableProperty] private Waiter? selectedWaiter;

        // Update CanExecute when selection changes
        partial void OnSelectedWaiterChanged(Waiter? value)
            => DeleteWaiterCommand.NotifyCanExecuteChanged();


        // CanExecute for delete
        public bool CanDeleteWaiter => SelectedWaiter != null;

        private bool CanDelete(Waiter? w) => w is not null;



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

        
        [RelayCommand]
        private void AddWaiter(PasswordBox? pwdBox)
        {
            try
            {
                var password = pwdBox?.Password ?? string.Empty;

                // Validate required fields
                if (string.IsNullOrWhiteSpace(NewWaiterFirstName) ||
                    string.IsNullOrWhiteSpace(NewWaiterLastName) ||
                    string.IsNullOrWhiteSpace(NewWaiterEmail) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    _messageService.ShowErrorMessage("Fyll i alla obligatoriska fält. (Validering)");
                    return;
                }

                var waiter = new Waiter
                {
                    FirstName = NewWaiterFirstName!,
                    LastName = NewWaiterLastName!,
                    Email = NewWaiterEmail!,
                    PhoneNumber = NewWaiterPhone ?? "",
                    RestaurantId = NewWaiterRestaurantId
                };

                _dataLoaderService.AddWaiter(waiter, password);

                _messageService.ShowSuccessMessage("Servitör skapades. Klart!");

                // Clear fields and password box
                NewWaiterFirstName = NewWaiterLastName = NewWaiterEmail = NewWaiterPhone = string.Empty;
                NewWaiterRestaurantId = 0;
                pwdBox?.Clear();
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage(ex.Message);
            }
        }

        [RelayCommand]
        private void LoadWaiters()
        {
            try
            {
                var list = _dataLoaderService.GetAllWaiters(); // IEnumerable<Waiter>
                Waiters.Clear();
                foreach (var w in list)
                    Waiters.Add(w);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage(ex.Message);
            }
        }

        /*[RelayCommand(CanExecute = nameof(CanDeleteWaiter))]
        private void DeleteWaiter()
        {
            if (SelectedWaiter is null) return;

            try
            {
                _dataLoaderService.DeleteWaiter(SelectedWaiter.EmployeeId);
                Waiters.Remove(SelectedWaiter);
                _messageService.ShowSuccessMessage("Servitören togs bort.");
                SelectedWaiter = null;
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage(ex.Message);
            }
        }*/

        [RelayCommand(CanExecute = nameof(CanDelete))]
        private void DeleteWaiter(Waiter? w)
        {
            if (w is null) return;

            try
            {
                _dataLoaderService.DeleteWaiter(w.EmployeeId);   // BL/UoW does Save();
                Waiters.Remove(w);                               // update UI
                SelectedWaiter = null;                           // clear selection
                _messageService.ShowSuccessMessage("Servitören togs bort.");
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage(ex.Message);
            }
        }

    }
}
