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
        
        /// <summary>
        /// Hittar en region baserat på ID från en given collection
        /// </summary>
        Region? FindRegionById(IEnumerable<Region> regions, int regionId);
    }
}
