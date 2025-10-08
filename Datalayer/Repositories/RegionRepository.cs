using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class RegionRepository : Repository<Region, RestoNationContext>, IRegionRepository
    {
        public RegionRepository(RestoNationContext context)
            : base(context)
        {
        }
        public IEnumerable<Region> GetAllRegions()
        {
            return Context.Regions
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .ToList();
        }

        /// <summary>
        /// Hittar en region baserat på ID från en given collection
        /// Använder explicit loop istället för LINQ lambda
        /// </summary>
        public Region? FindRegionById(IEnumerable<Region> regions, int regionId)
        {
            foreach (Region region in regions)
            {
                if (region.RegionId == regionId)
                {
                    return region;
                }
            }
            return null;
        }
    }
}
