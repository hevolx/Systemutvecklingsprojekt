using Businesslayer;
using Businesslayer.Controller;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Datalayer;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Entities;
using Entities.Model;
using Microsoft.EntityFrameworkCore; 
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    public partial class CustomerRegisterViewModel : NavigationViewModel
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        public ObservableCollection<Customer> customers;

        [ObservableProperty]
        private string? searchText;

        [ObservableProperty]
        private string? statusMessage;

        public CustomerRegisterViewModel(IDataLoaderService dataLoaderService, INavigationService navigationService)
            : base (navigationService)
        {
            _dataLoaderService = dataLoaderService;
            _navigationService = navigationService;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            // Genom att bara hämta kunder med lojalitetsnivå följer vi GDPR genom att hämta kunder som aktivt valt att gå med i lojalitetsprogrammet med (e-postadress)
            // Den nya metoden laddar automatiskt Restaurant och Region
            IEnumerable<Customer> customerList = _dataLoaderService.GetCustomersWithLoyaltyLevel();
            Customers = new ObservableCollection<Customer>(customerList);
            StatusMessage = $"Visar {Customers.Count} lojalitetsmedlemmar";
        }

        /// <summary>
        /// Söker efter kunder baserat på telefonnummer eller e-postadress
        /// Använder den nya SearchCustomers-metoden som inkluderar Restaurant och Region
        /// Filtrerar endast lojalitetsmedlemmar för GDPR-överensstämmelse
        /// </summary>
        [RelayCommand]
        private void SearchCustomers()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                // Om sökfältet är tomt, visa alla kunder
                LoadCustomers();
                return;
            }

            try
            {
                // Använd den nya sökmetoden från repository
                var searchResults = _dataLoaderService.SearchCustomers(SearchText);
                
                Customers.Clear();
                foreach (var customer in searchResults)
                {
                    // Filtrera endast lojalitetsmedlemmar för att följa GDPR
                    // Detta säkerställer att takeaway-bokningar (som inte är kunder) inte visas
                    if (customer.IsLoyaltyMember)
                    {
                        Customers.Add(customer);
                    }
                }

                StatusMessage = $"Hittade {Customers.Count} lojalitetsmedlem(mar) som matchar '{SearchText}'";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Sökningen misslyckades: {ex.Message}";
            }
        }

        /// <summary>
        /// Rensar sökningen och visar alla kunder igen
        /// </summary>
        [RelayCommand]
        private void ClearSearch()
        {
            SearchText = string.Empty;
            LoadCustomers();
        }
    }
}
