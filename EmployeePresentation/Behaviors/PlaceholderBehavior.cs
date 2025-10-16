using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EmployeePresentation.Behaviors
{
    public static class PlaceholderBehavior
    {
        public static readonly DependencyProperty PlaceholderTextProperty =
            DependencyProperty.RegisterAttached(
                "PlaceholderText",
                typeof(string),
                typeof(PlaceholderBehavior),
                new PropertyMetadata(string.Empty, OnPlaceholderTextChanged));

        public static string GetPlaceholderText(DependencyObject obj)
        {
            return (string)obj.GetValue(PlaceholderTextProperty);
        }

        public static void SetPlaceholderText(DependencyObject obj, string value)
        {
            obj.SetValue(PlaceholderTextProperty, value);
        }

        private static void OnPlaceholderTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                textBox.Loaded += TextBox_Loaded;
                textBox.TextChanged += TextBox_TextChanged;
                textBox.GotFocus += TextBox_GotFocus;
                textBox.LostFocus += TextBox_LostFocus;
            }
            else if (d is ComboBox comboBox)
            {
                comboBox.Loaded += ComboBox_Loaded;
                comboBox.SelectionChanged += ComboBox_SelectionChanged;
            }
        }

        private static void TextBox_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateTextBoxPlaceholder(sender as TextBox);
        }

        private static void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateTextBoxPlaceholder(sender as TextBox);
        }

        private static void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            UpdateTextBoxPlaceholder(sender as TextBox);
        }

        private static void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            UpdateTextBoxPlaceholder(sender as TextBox);
        }

        private static void UpdateTextBoxPlaceholder(TextBox? textBox)
        {
            if (textBox == null) return;

            var placeholder = GetPlaceholderText(textBox);
            
            if (string.IsNullOrEmpty(textBox.Text) && !textBox.IsFocused)
            {
                textBox.Foreground = Brushes.Gray;
                textBox.Text = placeholder;
            }
            else if (textBox.Text == placeholder && textBox.IsFocused)
            {
                textBox.Text = string.Empty;
                textBox.Foreground = Brushes.Black;
            }
        }

        private static void ComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateComboBoxPlaceholder(sender as ComboBox);
        }

        private static void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateComboBoxPlaceholder(sender as ComboBox);
        }

        private static void UpdateComboBoxPlaceholder(ComboBox? comboBox)
        {
            if (comboBox == null) return;

            var placeholder = GetPlaceholderText(comboBox);
            
            if (comboBox.SelectedItem == null && !string.IsNullOrEmpty(placeholder))
            {
                comboBox.Foreground = Brushes.Gray;
                // För ComboBox, använd Text property om det är editable
                if (comboBox.IsEditable)
                {
                    comboBox.Text = placeholder;
                }
            }
            else
            {
                comboBox.Foreground = Brushes.Black;
            }
        }
    }
}
