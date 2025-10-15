using Businesslayer;
using Businesslayer.Controller;
using Datalayer;
using Entities;
using Entities.Model;
using Microsoft.EntityFrameworkCore; 
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePresentation.ViewModels
{
    public class CustomerRegisterViewModel
    {
        private readonly RestoNationContext _context;

        // ObservableCollection so DataGrid updates automatically
        public ObservableCollection<Customer> Customers { get; set; }

        public CustomerRegisterViewModel()
        {
            var optionsBuilder = new DbContextOptionsBuilder<RestoNationContext>();
            // You may need to specify the connection string or provider here, e.g.:
            // optionsBuilder.UseSqlServer("your_connection_string");
            _context = new RestoNationContext(optionsBuilder.Options);
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            // Fetch all customers from the database
            var customerList = _context.Customers.ToList();

            // Initialize the ObservableCollection
            Customers = new ObservableCollection<Customer>(customerList);
        }
    }
}
