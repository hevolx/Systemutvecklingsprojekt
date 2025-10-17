using EmployeePresentation.ViewModel.RestaurantManagerViewModels;
using System.Windows;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for EmailDialog.xaml
    /// Dialog för att skicka email med PDF-bilaga
    /// </summary>
    public partial class EmailDialog : Window
    {
        public EmailDialog(EmailDialogViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
