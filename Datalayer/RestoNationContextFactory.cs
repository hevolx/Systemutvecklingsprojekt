using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer
{
    public class RestoNationContextFactory : IDesignTimeDbContextFactory<RestoNationContext>
    {
        public RestoNationContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<RestoNationContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RestoNationDB;Trusted_Connection=True;");

            return new RestoNationContext(optionsBuilder.Options);
        }
    }
}
