using Businesslayer.Controller.Interfaces;
using Datalayer;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller
{
    public class MenuItemController : IMenuItemController
    {
        private readonly IUnitOfWork _unitOfWork; 
        
        public MenuItemController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /* CRUD-operationer */

        #region AddMenuItem / CREATE
        public void AddMenuItem (MenuItem item, int employeeId)
        {
            _unitOfWork.MenuItems.Add(item); //Lägger till ny item i databasen.
            _unitOfWork.Save(); //Sparar ändringar. Ny item tillagd.

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(employeeId);
            string logMessage = $"Menyobjekt '{item.Name}' (ID: {item.MenuItemId}) skapat av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.MenuItem, logMessage);
        }
        #endregion

        #region GetMenuItem / READ
        public IEnumerable<MenuItem> GetAllMenuItems() //IEnumerable = lista 
        {
            return _unitOfWork.MenuItems.GetAll(); //Hämtar alla.
        }

        public IEnumerable<MenuItem> GetActiveMenuItems()
        {
            return _unitOfWork.MenuItems.GetActiveMenuItems(); //Hämtar endast aktiva (ej borttagna).
        }

        public IEnumerable<MenuItem> GetStandardMenuItems()
        {
            return _unitOfWork.MenuItems.GetStandardMenuItems(); //Hämtar endast standardmenyn (ej restaurang-specifika).
        }

        public MenuItem? GetMenuItem(int id)
        {
            return _unitOfWork.MenuItems.Get(id); //Hämtar bara en, efter id (primary key).
        }
        #endregion

        #region UpdateMenuItem / UPDATE
        public void UpdateMenuItem(MenuItem item, int? employeeId)
        {
            _unitOfWork.Save(); //Sparar bara ändringar.

            // Logga händelsen
            string logMessage = $"Menyobjekt '{item.Name}' (ID: {item.MenuItemId}) uppdaterat";
            if (employeeId.HasValue)
            {
                var employee = _unitOfWork.Employees.Get(employeeId.Value);
                if (employee != null)
                    logMessage += $" av {employee.FirstName} {employee.LastName}";
            }
            _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.MenuItem, logMessage);
        }
        #endregion

        #region DeleteMenuItem / DELETE
        public void DeleteMenuItem(MenuItem item, int? employeeId = null)
        {
            string itemName = item.Name;
            int itemId = item.MenuItemId;
            
            _unitOfWork.MenuItems.Remove(item); //Raderar item ur databasen (HARD DELETE).
            _unitOfWork.Save(); //Sparar ändringar. Item raderad.

            // Logga händelsen
            string logMessage = $"Menyobjekt '{itemName}' (ID: {itemId}) permanent borttaget";
            if (employeeId.HasValue)
            {
                var employee = _unitOfWork.Employees.Get(employeeId.Value);
                if (employee != null)
                    logMessage += $" av {employee.FirstName} {employee.LastName}";
            }
            _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.MenuItem, logMessage);
        }

        public void SoftDeleteMenuItem(MenuItem item, int? employeeId = null)
        {
            _unitOfWork.MenuItems.SoftDelete(item); //Markerar item som borttagen (SOFT DELETE).
            _unitOfWork.Save(); //Sparar ändringar. Item arkiverad.

            // Logga händelsen
            string logMessage = $"Menyobjekt '{item.Name}' (ID: {item.MenuItemId}) arkiverat (soft delete)";
            if (employeeId.HasValue)
            {
                var employee = _unitOfWork.Employees.Get(employeeId.Value);
                if (employee != null)
                    logMessage += $" av {employee.FirstName} {employee.LastName}";
            }
            _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.MenuItem, logMessage);
        }
        #endregion
    }
}
