using Datalayer.Repositories.Interfaces;
using Entities.Model.Employees;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace Datalayer.Repositories
{
    public class Repository<TEntity, TContext> : IRepository<TEntity>
        where TEntity : class
        where TContext : DbContext
    {
        protected readonly TContext Context;

        public Repository(TContext context)
        {
            Context = context;
        }

        public IEnumerable<TEntity> GetAll()
        {
            return Context.Set<TEntity>().ToList();
        }

        public TEntity? Get(int id)
        {
            return Context.Set<TEntity>().Find(id);
        }

        public IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
        {
            return Context.Set<TEntity>().Where(predicate);
        }

        public void Add(TEntity entity)
        {
            if (entity is null) 
            {
                throw new ArgumentNullException(nameof(entity));
            } else
            {
                Context.Set<TEntity>().Add(entity);
            }
        }

        public void AddRange(IEnumerable<TEntity> entities)
        {
            if (entities is null)
            {
                throw new ArgumentNullException(nameof(entities));
            } else
            {
                Context.Set<TEntity>().AddRange(entities);
            }
        }

        public void Remove(TEntity entity)
        {
            if (entity is null)
            {
                throw new ArgumentNullException(nameof(entity));
            } else
            {
                Context.Set<TEntity>().Remove(entity);
            }
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            if (entities is null)
            {
                throw new ArgumentNullException(nameof(entities));
            } else
            {
                Context.Set<TEntity>().RemoveRange(entities);
            }
        }

        

        /*public virtual void Update(TEntity entity)  //2025-10-12  use later for generic purpose
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            Context.Attach(entity);
            Context.Entry(entity).State = EntityState.Modified;
        }*/



        // Update 
        public void Update(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            // Get the primary key name dynamically (works for EmployeeId, WaiterId, etc.)
            var keyName = Context.Model.FindEntityType(typeof(TEntity))?
                .FindPrimaryKey()?
                .Properties
                .Select(x => x.Name)
                .Single();

            if (keyName != null)
            {
                // Get the key value from the incoming entity
                var keyValue = typeof(TEntity).GetProperty(keyName)?.GetValue(entity);

                // Find if the entity is already being tracked with that key
                var existingEntity = Context.Set<TEntity>().Local
                    .FirstOrDefault(e =>
                    {
                        var existingKey = typeof(TEntity).GetProperty(keyName)?.GetValue(e);
                        return existingKey != null && existingKey.Equals(keyValue);
                    });

                // Detach existing tracked entity if found
                if (existingEntity != null)
                {
                    Context.Entry(existingEntity).State = EntityState.Detached;
                }
            }

            Context.Attach(entity);
            Context.Entry(entity).State = EntityState.Modified;
        }



    }
}
