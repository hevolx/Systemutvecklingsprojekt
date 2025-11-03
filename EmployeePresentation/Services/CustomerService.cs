using EmployeePresentation.Services.Interfaces;
using Entities.Model;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Implementering av ICustomerService
    /// Följer Singleton pattern - en enda instans delas mellan alla ViewModels
    /// Följer Observer pattern - meddelar prenumeranter när kunder skapas eller uppdateras
    /// </summary>
    public class CustomerService : ICustomerService
    {
        /// <summary>
        /// Event som triggas när en ny kund har skapats
        /// </summary>
        public event EventHandler<CustomerCreatedEventArgs>? CustomerCreated;

        /// <summary>
        /// Event som triggas när en kund har uppdaterats
        /// </summary>
        public event EventHandler<CustomerUpdatedEventArgs>? CustomerUpdated;

        /// <summary>
        /// Notifierar prenumeranter om att en kund har skapats
        /// </summary>
        public void NotifyCustomerCreated(Customer customer)
        {
            CustomerCreated?.Invoke(this, new CustomerCreatedEventArgs(customer));
        }

        /// <summary>
        /// Notifierar prenumeranter om att en kund har uppdaterats
        /// </summary>
        public void NotifyCustomerUpdated(Customer customer)
        {
            CustomerUpdated?.Invoke(this, new CustomerUpdatedEventArgs(customer));
        }
    }
}
