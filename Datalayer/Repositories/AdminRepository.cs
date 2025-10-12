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

        /*public void UpdateWaiter(Admin entity) // Edit existing waiters   -----> implement later
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var keyName = Context.Model.FindEntityType(typeof(Admin))?
                .FindPrimaryKey()?
                .Properties
                .Select(x => x.Name)
                .Single();

            if (keyName != null)
            {
                var keyValue = typeof(Admin).GetProperty(keyName)?.GetValue(entity);

                var existingEntity = Context.Set<Admin>().Local
                    .FirstOrDefault(e =>
                    {
                        var existingKey = typeof(Admin).GetProperty(keyName)?.GetValue(e);
                        return existingKey != null && existingKey.Equals(keyValue);
                    });

                if (existingEntity != null)
                    Context.Entry(existingEntity).State = EntityState.Detached;
            }

            Context.Attach(entity);
            Context.Entry(entity).State = EntityState.Modified;
        }*/
    }
   
}
