using Datalayer;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller
{
    public class MenuItemController
    {
        private readonly IUnitOfWork _unitOfWork; //Ny instans.
        public MenuItemController()
        {
            _unitOfWork = new UnitOfWork(); //Ny instans.
        }

        /* CRUD-operationer */

        #region AddMenuItem / CREATE
        public void AddMenuItem (MenuItem item)
        {
            _unitOfWork.MenuItems.Add(item); //Lägger till ny item i databasen.
            _unitOfWork.Save(); //Sparar ändringar. Ny item tillagd.
        }
        #endregion

        #region GetMenuItem / READ
        public IEnumerable<MenuItem> GetMenuItems() //IEnumerable = lista 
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
        public void UpdateMenuItem(MenuItem item)
        {
            _unitOfWork.Save(); //Sparar bara ändringar.
        }
        #endregion

        #region DeleteMenuItem / DELETE
        public void DeleteMenuItem(MenuItem item)
        {
            _unitOfWork.MenuItems.Remove(item); //Raderar item ur databasen (HARD DELETE).
            _unitOfWork.Save(); //Sparar ändringar. Item raderad.
        }

        public void SoftDeleteMenuItem(MenuItem item)
        {
            _unitOfWork.MenuItems.SoftDelete(item); //Markerar item som borttagen (SOFT DELETE).
            _unitOfWork.Save(); //Sparar ändringar. Item arkiverad.
        }
        #endregion
    }
}
