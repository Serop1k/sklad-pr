using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace sklad
{
    public partial class EditDialog : Window
    {
        public string Result { get; private set; }
        public string DialogTitle { get; set; }
        public string Message { get; set; }
        public bool IsCategoryDialog { get; set; }
        private List<string> _categories;

        public EditDialog(string title, string message, string currentValue, List<string> categories = null)
        {
            InitializeComponent();
            DialogTitle = title;
            Message = message;
            _categories = categories;
            IsCategoryDialog = categories != null;

            // Настраиваем элементы в зависимости от типа диалога
            if (IsCategoryDialog)
            {
                // Диалог для категории - используем ComboBox
                EditTextBox.Visibility = Visibility.Collapsed;
                CategoryComboBox.Visibility = Visibility.Visible;

                CategoryComboBox.ItemsSource = _categories;
                if (!string.IsNullOrEmpty(currentValue) && _categories.Contains(currentValue))
                {
                    CategoryComboBox.SelectedItem = currentValue;
                }
                else if (_categories.Any())
                {
                    CategoryComboBox.SelectedIndex = 0;
                }
            }
            else
            {
                // Обычный диалог - используем TextBox
                EditTextBox.Visibility = Visibility.Visible;
                CategoryComboBox.Visibility = Visibility.Collapsed;
                EditTextBox.Text = currentValue;

                // Устанавливаем фокус на текстовое поле
                EditTextBox.Focus();
                EditTextBox.SelectAll();
            }

            DataContext = this;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsCategoryDialog)
            {
                Result = CategoryComboBox.SelectedItem?.ToString();
            }
            else
            {
                Result = EditTextBox.Text;
            }

            if (string.IsNullOrWhiteSpace(Result))
            {
                MessageBox.Show("Значение не может быть пустым", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}