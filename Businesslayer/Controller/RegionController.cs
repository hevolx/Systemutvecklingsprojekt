using Businesslayer.Controller.Interfaces;
using Datalayer;
using Entities.Model;
using Entities.Model.Employees;
using System.Runtime.InteropServices;
using System.Security;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller for handling login operations.
    /// </summary>
    public class RegionController : IRegionController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="RegionController"/> class.
        /// </summary>
        public RegionController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<Region> GetAllRegions()
        {
            return _unitOfWork.Regions.GetAllRegions();
        }

        /// <summary>
        /// Hittar en region baserat på ID från en given collection
        /// </summary>
        public Region? FindRegionById(IEnumerable<Region> regions, int regionId)
        {
            return _unitOfWork.Regions.FindRegionById(regions, regionId);
        }
    }
}