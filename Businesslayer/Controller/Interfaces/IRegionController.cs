using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface IRegionController
    {
        IEnumerable<Region> GetAllRegions();

        Region? FindRegionById(IEnumerable<Region> regions, int regionId);
    }
}
