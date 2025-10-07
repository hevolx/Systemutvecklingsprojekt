using System.Windows.Controls;

namespace EmployeePresentation.View.UserControls
{
    /// <summary>
    /// Interaction logic for TableMap.xaml
    /// </summary>
    public partial class TableMap : UserControl
    {
        public TableMap()
        {
            InitializeComponent();
            // DataContext sätts från WaiterWorkspaceTemplate
            // Ingen egen ViewModel behövs här
        }
    }
}
