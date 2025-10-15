using Datalayer.Repositories.Interfaces;
using Entities.Model.Employees;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class AdminRepository : Repository<Admin, RestoNationContext>, IAdminRepository
    {
        public AdminRepository(RestoNationContext context)
            : base(context)
        {


        }
        // Add Admin specific query methods here if needed, using strongly typed Context.
        // Example:
        // public IEnumerable<Admin> GetActiveAdmins() => Context.Set<Admin>().Where(a => a.IsActive);

        

        // Only Admins can update waiters
        public void UpdateWaiter(Waiter waiter)
        {
            if (waiter == null)
                throw new ArgumentNullException(nameof(waiter));

            var keyName = Context.Model.FindEntityType(typeof(Waiter))?
                .FindPrimaryKey()?
                .Properties
                .Select(x => x.Name)
                .SingleOrDefault();

            if (keyName != null)
            {
                var keyValue = typeof(Waiter).GetProperty(keyName)?.GetValue(waiter);

                var existingEntity = Context.Set<Waiter>().Local
                    .FirstOrDefault(e =>
                    {
                        var existingKey = typeof(Waiter).GetProperty(keyName)?.GetValue(e);
                        return existingKey != null && existingKey.Equals(keyValue);
                    });

                if (existingEntity != null)
                    Context.Entry(existingEntity).State = EntityState.Detached;
            }

            Context.Attach(waiter);
            Context.Entry(waiter).State = EntityState.Modified;
        }
    }
   
}
