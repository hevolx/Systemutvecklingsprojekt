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
    public class RegionController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="RegionController"/> class.
        /// </summary>
        public RegionController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public IEnumerable<Region> GetAllRegions()
        {
            return _unitOfWork.Regions.GetAllRegions();
        }
    }
}