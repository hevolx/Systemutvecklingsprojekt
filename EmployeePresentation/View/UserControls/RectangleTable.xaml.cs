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
                typeof(Table.TableStatus),
                typeof(RectangleTable),
                new PropertyMetadata(Table.TableStatus.Ledigt));

        public static readonly DependencyProperty NumberOfSeatsProperty =
            DependencyProperty.Register(
                nameof(NumberOfSeats),
                typeof(int),
                typeof(RectangleTable),
                new PropertyMetadata(0));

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

        public int NumberOfSeats
        {
            get => (int)GetValue(NumberOfSeatsProperty);
            set => SetValue(NumberOfSeatsProperty, value);
        }

        public RectangleTable()
        {
            InitializeComponent();
        }
    }
}
