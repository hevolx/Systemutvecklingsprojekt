using Entities.Model;

namespace EmployeePresentation.Services.Interfaces
{
    /// <summary>
    /// Interface för kundservice
    /// Följer Observer pattern - meddelar prenumeranter när kunder uppdateras eller skapas
    /// Följer Dependency Inversion Principle - andra klasser beror på denna abstraktion
    /// </summary>
    public interface ICustomerService
    {
        /// <summary>
        /// Event som triggas när en kund har skapats
        /// </summary>
        event EventHandler<CustomerCreatedEventArgs>? CustomerCreated;

        /// <summary>
        /// Event som triggas när en kund har uppdaterats
        /// </summary>
        event EventHandler<CustomerUpdatedEventArgs>? CustomerUpdated;

        /// <summary>
        /// Notifierar prenumeranter om att en kund har skapats
        /// </summary>
        void NotifyCustomerCreated(Customer customer);

        /// <summary>
        /// Notifierar prenumeranter om att en kund har uppdaterats
        /// </summary>
        void NotifyCustomerUpdated(Customer customer);
    }

    /// <summary>
    /// Event args för CustomerCreated event
    /// </summary>
    public class CustomerCreatedEventArgs : EventArgs
    {
        public Customer Customer { get; }

        public CustomerCreatedEventArgs(Customer customer)
        {
            Customer = customer;
        }
    }

    /// <summary>
    /// Event args för CustomerUpdated event
    /// </summary>
    public class CustomerUpdatedEventArgs : EventArgs
    {
        public Customer Customer { get; }

        public CustomerUpdatedEventArgs(Customer customer)
        {
            Customer = customer;
        }
    }
}
