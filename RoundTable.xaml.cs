using System.Windows;
using System.Windows.Controls;
using static Entities.Model.Table;

namespace EmployeePresentation.View.UserControls
{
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
                new PropertyMetadata(TableStatus.Ledigt));

        public int TableNumber
        {
            get => (int)GetValue(TableNumberProperty);
            set => SetValue(TableNumberProperty, value);
        }

        public TableStatus Status
        {
            get => (TableStatus)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public RoundTable()
        {
            InitializeComponent();
        }
    }
}