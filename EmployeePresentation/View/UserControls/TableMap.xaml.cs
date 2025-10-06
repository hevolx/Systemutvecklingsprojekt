using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Entities.Model;
using EmployeePresentation.ViewModel;
using EmployeePresentation.Services;

namespace EmployeePresentation.View.UserControls
{
    /// <summary>
    /// Interaction logic for TableMap.xaml
    /// </summary>
    public partial class TableMap : UserControl
    {
        public TableMapViewModel ViewModel { get; }

        public TableMap()
        {
            InitializeComponent();
            ViewModel = new TableMapViewModel(new DataLoaderService());
            DataContext = ViewModel;
        }

        /// <summary>
        /// Laddar bord från en restaurang
        /// </summary>
        public void LoadRestaurant(int restaurantId)
        {
            ViewModel.LoadTablesForRestaurant(restaurantId);
            RenderTables();
        }

        /// <summary>
        /// Renderar alla bord dynamiskt på gridet
        /// </summary>
        private void RenderTables()
        {
            // Rensa befintliga bord (förutom RowDefinitions och ColumnDefinitions)
            var itemsToRemove = TableGrid.Children.OfType<UIElement>().ToList();
            foreach (var item in itemsToRemove)
            {
                TableGrid.Children.Remove(item);
            }

            // Lägg till alla bord från ViewModel
            foreach (var table in ViewModel.Tables)
            {
                var roundTable = new RoundTable
                {
                    TableNumber = table.TableNumber,
                    Status = table.Status
                };

                // Sätt position i gridet
                Grid.SetRow(roundTable, table.GridRow);
                Grid.SetColumn(roundTable, table.GridColumn);

                TableGrid.Children.Add(roundTable);
            }
        }
    }
}
