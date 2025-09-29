using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface IRegionRepository : IRepository<Region>
    {
        IEnumerable<Region> GetAllRegions();
    }
}
