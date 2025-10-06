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
using Table = Entities.Model.Table;

namespace EmployeePresentation.View.UserControls
{
    /// <summary>
    /// Interaction logic for RoundTable.xaml
    /// </summary>
    public partial class RoundTable : UserControl
    {
        // Dependency Properties för UI-konfiguration
        public static readonly DependencyProperty TableNumberProperty =
            DependencyProperty.Register(
                nameof(TableNumber),
                typeof(int),
                typeof(RoundTable));

        public static readonly DependencyProperty StatusProperty =
            DependencyProperty.Register(
                nameof(Status),
                typeof(TableStatus),
                typeof(RoundTable),
                new PropertyMetadata(Table.TableStatus.Ledigt));

        public int TableNumber
        {
            get => (int)GetValue(TableNumberProperty);
            set => SetValue(TableNumberProperty, value);
        }

        public Table.TableStatus Status
        {
            get => (Table.TableStatus)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public RoundTable()
        {
            InitializeComponent();
        }
    }
}
