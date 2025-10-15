using Entities.Model;
using EmployeePresentation.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePresentation.ViewModel
{
    public class MenuItemViewModel
    {
        public readonly DataLoaderService _dataLoaderService;

        public MenuItemViewModel()
        {
            _dataLoaderService = new DataLoaderService();
        }

        /* CRUD igen */

        #region CREATE
        public void AddMenuItem(int menuItemId, string name, decimal price, decimal vat, MenuItem.MenuItemCategory category)
        {
            var menuItem = new MenuItem
            {
                MenuItemId = menuItemId,
                Name = name,
                Price = price,
                VAT = vat,
                Category = category
            };

          


        _dataLoaderService.AddMenuItem(menuItem);
        }
        #endregion

        #region READ
        public IEnumerable<MenuItem> GetMenuItems()
        {
            return _dataLoaderService.GetMenuItems();
        }
        #endregion

        #region UPDATE
        public void UpdateMenuItem(MenuItem menuItem)
        {
            _dataLoaderService.UpdateMenuItem(menuItem);
        }
        #endregion

        #region DELETE
        public void DeleteMenuItem(MenuItem menuItem)
        {
            _dataLoaderService.DeleteMenuItem(menuItem);
        }
        #endregion
    }
}
