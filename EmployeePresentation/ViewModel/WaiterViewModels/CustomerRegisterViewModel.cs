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
        }
    }
}
