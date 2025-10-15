using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using EmployeePresentation.ViewModel;
using ModelMenuItem = Entities.Model.MenuItem; // Alias för att inte krocka med WPF.MenuItem

namespace EmployeePresentation.Views
{
    public partial class MenuItemView : Window
    {
        private readonly MenuItemViewModel _viewModel;

        // Rätt sparas efter redigering.
        private ModelMenuItem? _editingItem = null;

        public MenuItemView()
        {
            InitializeComponent();

            _viewModel = new MenuItemViewModel();

            // ViewModel kopplas till View.
            this.DataContext = _viewModel;

            LoadMenuItems();
        }

        // Hanterar punkt/komma vid decimalinmatning.
        private bool TryParseDecimal(string text, out decimal value)
        {
            // Försök först med aktuell kultur (svenska – använder komma)
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
                return true;

            // Försök sedan med invariant kultur (engelska – använder punkt)
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        // Alla rätter syns i tabellen.
        private void LoadMenuItems()
        {
            dgMenuItems.ItemsSource = _viewModel.GetMenuItems().ToList();
        }

        // --- LÄGG TILL & SPARA ÄNDRING ---
        private void AddMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = txtName.Text;

                // Pris accepterar både punkt och komma.
                if (!TryParseDecimal(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Felaktigt prisformat, använd t.ex. 129,50 eller 129.50");
                    return;
                }

                // Moms accepterar både punkt och komma.
                if (!TryParseDecimal(txtVat.Text, out decimal vat))
                {
                    MessageBox.Show("Felaktigt momsformat, använd t.ex. 12,5 eller 12.5");
                    return;
                }

                string categoryText = (cmbCategory.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Middag";
                var category = Enum.Parse<ModelMenuItem.MenuItemCategory>(categoryText);

                if (_editingItem == null)
                {
                    // --- LÄGG TILL NY RÄTT ---
                    _viewModel.AddMenuItem(0, name, price, vat, category);
                    MessageBox.Show("Ny rätt tillagd!", "Klar", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // --- UPPDATERA BEFINTLIG RÄTT ---
                    _editingItem.Name = name;
                    _editingItem.Price = price;
                    _editingItem.VAT = vat;
                    _editingItem.Category = category;

                    _viewModel.UpdateMenuItem(_editingItem);
                    MessageBox.Show("Rätt uppdaterad!", "Klar", MessageBoxButton.OK, MessageBoxImage.Information);

                    _editingItem = null;
                    AddMenuItemButton.Content = "Lägg till";
                }

                LoadMenuItems();
                ClearFields(); // Rensar fälten efter varje åtgärd
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fel: {ex.Message}");
            }
        }

        // --- DUBBELKLICK FÖR ATT REDIGERA ---
        private void dgMenuItems_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgMenuItems.SelectedItem is ModelMenuItem selected)
            {
                _editingItem = selected;

                txtName.Text = selected.Name;
                txtPrice.Text = selected.Price.ToString(CultureInfo.CurrentCulture);
                txtVat.Text = selected.VAT.ToString(CultureInfo.CurrentCulture);
                cmbCategory.SelectedItem = cmbCategory.Items
                    .OfType<ComboBoxItem>()
                    .FirstOrDefault(i => i.Content.ToString() == selected.Category.ToString());

                AddMenuItemButton.Content = "Spara ändring";
            }
        }

        // --- TA BORT RÄTT ---
        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgMenuItems.SelectedItem is ModelMenuItem selected)
            {
                _viewModel.DeleteMenuItem(selected);
                MessageBox.Show("Rätt borttagen!", "Klar", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadMenuItems();
            }
            else
            {
                MessageBox.Show("Välj en rätt först.");
            }
        }

        // --- UPPDATERA LISTAN ---
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadMenuItems();
        }

        // --- RENSAR FORMULÄRET ---
        private void ClearFields()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtVat.Clear();
            cmbCategory.SelectedIndex = -1;
        }

        // --- ENKEL "PLACEHOLDER"-FUNKTIONSKOD ---
        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb && (tb.Text == "Namn" || tb.Text == "Pris" || tb.Text == "Moms"))
            {
                tb.Text = "";
                tb.Foreground = Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb && string.IsNullOrWhiteSpace(tb.Text))
            {
                if (tb.Name == "txtName") tb.Text = "Namn";
                else if (tb.Name == "txtPrice") tb.Text = "Pris";
                else if (tb.Name == "txtVat") tb.Text = "Moms";
                tb.Foreground = Brushes.Gray;
            }
        }
    }
}
