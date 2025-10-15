using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace EmployeePresentation.ViewModel
{
    public partial class CustomerManagementViewModel : NavigationViewModel
    {
        private readonly DataLoaderService _data;
        private readonly NavigationService _navigationService;

        public CustomerManagementViewModel()
        {
            _data = new DataLoaderService();
            _navigationService = new NavigationService();
            // …din befintliga init…
        }

        // ------- Formfält (binds från XAML) -------
        [ObservableProperty] private string? memberFirstName;
        [ObservableProperty] private string? memberLastName;
        [ObservableProperty] private string? memberEmail;
        [ObservableProperty] private string? memberPhone;
        [ObservableProperty] private int memberRestaurantId; // sätt detta t.ex. från inloggad servitörs restaurang

        [ObservableProperty] private int? selectedCustomerId;
        [ObservableProperty] private string? statusText;

        // ------- Kommandon -------
        [RelayCommand]
        private void CreateMember()
        {
            var (created, errors) = _data._customerController.CreateCustomer(
                MemberFirstName ?? "", MemberLastName ?? "", MemberEmail ?? "", MemberPhone ?? "", MemberRestaurantId);

            StatusText = errors.Any()
                ? string.Join("\n", errors)
                : $"Skapade medlem #{created!.CustomerId} ({created.FullName}).";
        }

        [RelayCommand]
        private void UpdateMember()
        {
            if (SelectedCustomerId is null) { StatusText = "Välj en kund (ID) att uppdatera."; return; }

            var (updated, errors) = _data._customerController.UpdateCustomer(
                SelectedCustomerId.Value, MemberFirstName ?? "", MemberLastName ?? "", MemberEmail ?? "", MemberPhone ?? "");

            StatusText = errors.Any()
                ? string.Join("\n", errors)
                : $"Uppdaterade medlem #{updated!.CustomerId} ({updated.FullName}).";
        }

        [RelayCommand]
        private void DeleteMember()
        {
            if (SelectedCustomerId is null) { StatusText = "Välj en kund (ID) att ta bort."; return; }

            if (_data._customerController.DeleteCustomer(SelectedCustomerId.Value, out var err))
                StatusText = $"Tog bort medlem #{SelectedCustomerId.Value}.";
            else
                StatusText = err;
        }

        [RelayCommand]
        private void OpenCustomerRegister()
        {
            _navigationService.NavigateToCustomerRegisterView();
        }
    }
}

