using Entities.Model.Employees;

namespace Datalayer.Repositories.Interfaces
{
    public interface IAdminRepository : IRepository<Admin>
    {
        //void UpdateWaiter(Admin entity);
        void UpdateWaiter(Waiter waiter);

        void DeleteCustomer(int customerId, int deletedByEmployeeId);

        IEnumerable<Admin> GetAllWithRestaurant();

        void UpdateAdmin(Admin admin);
    }
}
