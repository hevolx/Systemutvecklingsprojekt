using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface IRepository<TEntity>
    {
        // Metod som hämtar en enskild entitet baserat på dess unika identifierare (ID).
        TEntity? Get(int id);

        // Metod för att hämta alla entiteter.
        IEnumerable<TEntity> GetAll();

        // Metod som hämtar en samling entiteter som matchar mot ett angivet villkor.
        IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate);

        // Lägger till en entitet
        void Add(TEntity entity);

        // Används om man vill lägga till en lista med entiteter.
        void AddRange(IEnumerable<TEntity> entities);

        // Tar bort en entitet
        void Remove(TEntity entity);

        // Används om man vill ta bort en lista med entiteter
        void RemoveRange(IEnumerable<TEntity> entities);

        //void Update(TEntity entity);
    }
}
