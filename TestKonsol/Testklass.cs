using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeePresentation.ViewModel; // viewmodel-namespace
using Entities.Model;

namespace TestKonsol
{
    public class Testklass
    {
        public static void Run()
        {
            // Skapar ViewModel-objektet (det pratar automatiskt med resten av programmet)
            var vm = new MenuItemViewModel();

            Console.WriteLine("=== TEST: CREATE ===");
            vm.AddMenuItem(1, "Köttbullar med potatis", 125, 12, MenuItem.MenuItemCategory.Middag);
            Console.WriteLine("En rätt har lagts till.\n");

            Console.WriteLine("=== TEST: READ ===");
            foreach (var item in vm.GetMenuItems())
                Console.WriteLine($"{item.MenuItemId}: {item.Name} - {item.Price} kr ({item.Category})");

            Console.WriteLine("\n=== TEST: UPDATE ===");
            var first = vm.GetMenuItems().FirstOrDefault();
            if (first != null)
            {
                first.Price = 135;
                vm.UpdateMenuItem(first);
                Console.WriteLine($"{first.Name} uppdaterades till nytt pris {first.Price} kr.\n");
            }

            Console.WriteLine("=== TEST: DELETE ===");
            if (first != null)
            {
                vm.DeleteMenuItem(first);
                Console.WriteLine($"{first.Name} togs bort.\n");
            }

            Console.WriteLine("=== TEST: READ EFTER DELETE ===");
            foreach (var item in vm.GetMenuItems())
                Console.WriteLine($"{item.MenuItemId}: {item.Name}");

            Console.WriteLine("\nTesten är klar!");
        }
    }
}
