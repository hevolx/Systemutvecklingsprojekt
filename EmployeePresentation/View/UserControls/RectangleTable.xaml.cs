using System.Windows;
using System.Windows.Controls;
using Table = Entities.Model.Table;

namespace EmployeePresentation.View.UserControls
{
    /// <summary>
    /// Interaction logic for RectangleTable.xaml
    /// </summary>
    public partial class RectangleTable : UserControl
    {
        // Dependency Properties för UI-konfiguration
        public static readonly DependencyProperty TableNumberProperty =
            DependencyProperty.Register(
                nameof(TableNumber),
                typeof(int),
                typeof(RectangleTable));

        public static readonly DependencyProperty StatusProperty =
            DependencyProperty.Register(
                nameof(Status),
                typeof(TableStatus),
                typeof(RectangleTable),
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
        public RectangleTable()
        {
            InitializeComponent();
        }
    }
}
