using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        // Metod som hämtar en enskild entitet baserat på dess unika identifierare (ID).
        T Get(int id);

        // Metod för att hämta alla entiteter.
        IEnumerable<T> GetAll();

        // Metod som hämtar en samling entiteter som matchar mot ett angivet villkor.
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);

        // Lägger till en entitet
        void Add(T entity);

        // Används om man vill lägga till en lista med entiteter.
        //void AddRange(IEnumerable<T> entities);

        // Tar bort en entitet
        void Remove(T entity);

        // Används om man vill ta bort en lista med entiteter
        //void RemoveRange(IEnumerable<T> entities);
    }
}
