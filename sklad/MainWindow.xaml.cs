using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace sklad
{
    public partial class MainWindow : Window
    {
        private IProductRepository _productRepository;
        private IReportService _reportService;
        private Product _selectedProduct;
        private Product _contextMenuProduct;

        // Поля для хранения отчетов
        private FlowDocument _stockReportDocument;
        private FlowDocument _lowStockReportDocument;
        private FlowDocument _categoryReportDocument;
        private FlowDocument _statisticsReportDocument;

        public MainWindow()
        {
            InitializeComponent();
            _productRepository = new ProductRepository();
            _reportService = new ReportService(_productRepository);

            // Инициализация документов отчетов
            InitializeReportDocuments();
            InitializeApplication();
        }

        private void InitializeReportDocuments()
        {
            // Создаем пустые документы для каждого типа отчета
            _stockReportDocument = CreateEmptyReportDocument("Выберите 'Отчет по остаткам' для генерации");
            _lowStockReportDocument = CreateEmptyReportDocument("Выберите 'Товары с низким запасом' для генерации");
            _categoryReportDocument = CreateEmptyReportDocument("Выберите 'Отчет по категориям' для генерации");
            _statisticsReportDocument = CreateEmptyReportDocument("Выберите 'Статистика склада' для генерации");

            // Устанавливаем начальный документ
            ReportRichTextBox.Document = CreateEmptyReportDocument("Выберите тип отчета для генерации");
        }

        private FlowDocument CreateEmptyReportDocument(string message)
        {
            var document = new FlowDocument();
            var paragraph = new Paragraph(new Run(message))
            {
                FontSize = 14,
                Foreground = Brushes.Gray,
                TextAlignment = TextAlignment.Center
            };
            document.Blocks.Add(paragraph);
            return document;
        }

        private void InitializeApplication()
        {
            LoadProducts();
            InitializeCategories();
            UpdateStatistics();
            UpdateTotalProductsCount();
        }

        private void LoadProducts()
        {
            var products = _productRepository.GetAllProducts();
            ProductsDataGrid.ItemsSource = products;
            UpdateItemCount(products.Count);
        }

        private void InitializeCategories()
        {
            var categories = new List<string> { "Все категории" };
            var allCategories = _productRepository.GetAllCategories();
            categories.AddRange(allCategories);

            CategoryFilterComboBox.ItemsSource = categories;
            CategoryFilterComboBox.SelectedIndex = 0;

            // Для формы управления используем только существующие категории (без "Все категории")
            CategoryComboBox.ItemsSource = allCategories;
            if (CategoryComboBox.Items.Count > 0)
                CategoryComboBox.SelectedIndex = 0;
        }
        private void UpdateItemCount(int count)
        {
            ItemCountTextBlock.Text = $"Товаров: {count}";
        }

        private void UpdateTotalProductsCount()
        {
            var totalProducts = _productRepository.GetAllProducts().Count;
            TotalProductsText.Text = $"Товаров: {totalProducts}";
        }

        private void UpdateStatistics()
        {
            var totalValue = _reportService.CalculateTotalInventoryValue();
            var totalProducts = _productRepository.GetAllProducts().Count;
            StatisticsTextBlock.Text = $"Всего товаров: {totalProducts} | Общая стоимость инвентаря: {totalValue:C}";
        }

        // Обработчик открытия контекстного меню
        private void ProductsDataGrid_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            var dataGrid = sender as DataGrid;
            if (dataGrid != null)
            {
                // Получаем продукт под курсором мыши
                var hitTestResult = VisualTreeHelper.HitTest(dataGrid, Mouse.GetPosition(dataGrid));
                if (hitTestResult != null)
                {
                    var row = FindParent<DataGridRow>(hitTestResult.VisualHit);
                    if (row != null)
                    {
                        _contextMenuProduct = row.Item as Product;
                    }
                }
            }
        }

        // Вспомогательный метод для поиска родительского элемента
        private static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            var parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            if (parent is T parentOfType) return parentOfType;
            return FindParent<T>(parent);
        }

        // Методы контекстного меню
        private void EditNameMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (_contextMenuProduct != null)
            {
                ShowEditDialog("Изменить название", "Введите новое название:", _contextMenuProduct.Name,
                    (newValue) =>
                    {
                        if (!string.IsNullOrWhiteSpace(newValue))
                        {
                            _contextMenuProduct.Name = newValue;
                            _productRepository.UpdateProduct(_contextMenuProduct);
                            LoadProducts();
                            UpdateStatistics();
                            StatusTextBlock.Text = $"Название товара изменено на: {newValue}";
                        }
                        else
                        {
                            MessageBox.Show("Название не может быть пустым", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    });
            }
        }

        private void EditDescriptionMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (_contextMenuProduct != null)
            {
                ShowEditDialog("Изменить описание", "Введите новое описание:", _contextMenuProduct.Description,
                    (newValue) =>
                    {
                        _contextMenuProduct.Description = newValue;
                        _productRepository.UpdateProduct(_contextMenuProduct);
                        LoadProducts();
                        StatusTextBlock.Text = "Описание товара изменено";
                    });
            }
        }

        private void EditCategoryMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (_contextMenuProduct != null)
            {
                // Получаем список существующих категорий
                var categories = _productRepository.GetAllCategories();

                ShowEditDialog("Изменить категорию", "Выберите категорию:", _contextMenuProduct.Category,
                    categories,
                    (newValue) =>
                    {
                        if (!string.IsNullOrWhiteSpace(newValue))
                        {
                            _contextMenuProduct.Category = newValue;
                            _productRepository.UpdateProduct(_contextMenuProduct);
                            LoadProducts();
                            UpdateStatistics();

                            // Обновляем список категорий в ComboBox если нужно
                            InitializeCategories();

                            StatusTextBlock.Text = $"Категория товара изменена на: {newValue}";
                        }
                    });
            }
        }


        private void EditPriceMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (_contextMenuProduct != null)
            {
                ShowEditDialog("Изменить цену", "Введите новую цену:", _contextMenuProduct.Price.ToString(),
                    (newValue) =>
                    {
                        if (decimal.TryParse(newValue, out decimal price) && price >= 0)
                        {
                            _contextMenuProduct.Price = price;
                            _productRepository.UpdateProduct(_contextMenuProduct);
                            LoadProducts();
                            UpdateStatistics();
                            StatusTextBlock.Text = $"Цена товара изменена на: {price:C}";
                        }
                        else
                        {
                            MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    });
            }
        }

        private void EditQuantityMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (_contextMenuProduct != null)
            {
                ShowEditDialog("Изменить количество", "Введите новое количество:", _contextMenuProduct.Quantity.ToString(),
                    (newValue) =>
                    {
                        if (int.TryParse(newValue, out int quantity) && quantity >= 0)
                        {
                            _contextMenuProduct.Quantity = quantity;
                            _productRepository.UpdateProduct(_contextMenuProduct);
                            LoadProducts();
                            UpdateStatistics();
                            StatusTextBlock.Text = $"Количество товара изменено на: {quantity}";
                        }
                        else
                        {
                            MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    });
            }
        }

        private void DeleteContextMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (_contextMenuProduct != null)
            {
                DeleteProduct(_contextMenuProduct.Id);
            }
        }

        // Метод для показа диалога редактирования
        private void ShowEditDialog(string title, string message, string currentValue, List<string> categories, Action<string> onSave)
        {
            var dialog = new EditDialog(title, message, currentValue, categories);
            if (dialog.ShowDialog() == true)
            {
                onSave(dialog.Result);
            }
        }
        private void ShowEditDialog(string title, string message, string currentValue, Action<string> onSave)
        {
            var dialog = new EditDialog(title, message, currentValue);
            if (dialog.ShowDialog() == true)
            {
                onSave(dialog.Result);
            }
        }

        // Новые методы для удаления товаров
        private void DeleteSelectedButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct != null)
            {
                DeleteProduct(_selectedProduct.Id);
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteProductFromGrid_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is int productId)
            {
                var product = _productRepository.GetProductById(productId);
                if (product != null)
                {
                    DeleteProduct(productId);
                }
            }
        }

        private void DeleteProduct(int productId)
        {
            var product = _productRepository.GetProductById(productId);
            if (product != null)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить товар '{product.Name}'?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _productRepository.DeleteProduct(productId);
                    ClearForm();
                    LoadProducts();
                    UpdateStatistics();
                    UpdateTotalProductsCount();
                    StatusTextBlock.Text = $"Товар '{product.Name}' успешно удален";
                }
            }
        }

        // Новые методы для быстрых действий
        private void RefreshStatsButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatistics();
            UpdateTotalProductsCount();
            StatusTextBlock.Text = "Статистика обновлена";
        }

        private void LoadAllProductsButton_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
            StatusTextBlock.Text = "Все товары загружены";
        }

        // Обработчики событий для вкладки просмотра товаров
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterProducts();
        }

        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterProducts();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            CategoryFilterComboBox.SelectedIndex = 0;
            StatusTextBlock.Text = "Фильтры сброшены";
        }

        private void FilterProducts()
        {
            var allProducts = _productRepository.GetAllProducts();
            var filteredProducts = allProducts;

            // Фильтрация по поисковому запросу
            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                filteredProducts = _productRepository.SearchProducts(SearchTextBox.Text);
            }

            // Фильтрация по категории
            if (CategoryFilterComboBox.SelectedIndex > 0)
            {
                var selectedCategory = CategoryFilterComboBox.SelectedItem.ToString();
                filteredProducts = filteredProducts.Where(p => p.Category == selectedCategory).ToList();
            }

            ProductsDataGrid.ItemsSource = filteredProducts;
            UpdateItemCount(filteredProducts.Count);
        }

        private void ProductsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedProduct = ProductsDataGrid.SelectedItem as Product;
            if (_selectedProduct != null)
            {
                // Заполняем форму данными выбранного товара
                ProductIdText.Text = $"ID: {_selectedProduct.Id}";
                NameTextBox.Text = _selectedProduct.Name;
                DescriptionTextBox.Text = _selectedProduct.Description;
                CategoryComboBox.SelectedItem = _selectedProduct.Category;
                PriceTextBox.Text = _selectedProduct.Price.ToString();
                QuantityTextBox.Text = _selectedProduct.Quantity.ToString();

                // Активируем кнопки управления
                UpdateButton.IsEnabled = true;
                DeleteButton.IsEnabled = true;
                AddButton.IsEnabled = false;

                SelectedProductText.Text = $"Выбран: {_selectedProduct.Name}";
            }
            else
            {
                SelectedProductText.Text = "Выберите товар";
            }
        }

        // Обработчики событий для вкладки управления товарами
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateProductForm())
            {
                try
                {
                    var product = new Product
                    {
                        Name = NameTextBox.Text,
                        Description = DescriptionTextBox.Text,
                        Category = CategoryComboBox.SelectedItem?.ToString(),
                        Price = decimal.Parse(PriceTextBox.Text),
                        Quantity = int.Parse(QuantityTextBox.Text)
                    };

                    _productRepository.AddProduct(product);
                    ClearForm();
                    LoadProducts();
                    UpdateStatistics();
                    UpdateTotalProductsCount();
                    StatusTextBlock.Text = "Товар успешно добавлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct != null && ValidateProductForm())
            {
                try
                {
                    _selectedProduct.Name = NameTextBox.Text;
                    _selectedProduct.Description = DescriptionTextBox.Text;
                    _selectedProduct.Category = CategoryComboBox.SelectedItem?.ToString();
                    _selectedProduct.Price = decimal.Parse(PriceTextBox.Text);
                    _selectedProduct.Quantity = int.Parse(QuantityTextBox.Text);

                    _productRepository.UpdateProduct(_selectedProduct);
                    LoadProducts();
                    UpdateStatistics();
                    StatusTextBlock.Text = "Товар успешно обновлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct != null)
            {
                DeleteProduct(_selectedProduct.Id);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            StatusTextBlock.Text = "Форма очищена";
        }

        private void ClearForm()
        {
            ProductIdText.Text = "Новый товар";
            NameTextBox.Text = "";
            DescriptionTextBox.Text = "";
            if (CategoryComboBox.Items.Count > 0)
                CategoryComboBox.SelectedIndex = 0;
            PriceTextBox.Text = "";
            QuantityTextBox.Text = "";

            UpdateButton.IsEnabled = false;
            DeleteButton.IsEnabled = false;
            AddButton.IsEnabled = true;

            ProductsDataGrid.SelectedItem = null;
            _selectedProduct = null;
            SelectedProductText.Text = "Выберите товар";
        }

        private bool ValidateProductForm()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        // Методы для отчетов
        private void GenerateStockReportButton_Click(object sender, RoutedEventArgs e)
        {
            var report = _reportService.GenerateStockReport();
            _stockReportDocument = DisplayStockReport(report);
            ReportRichTextBox.Document = _stockReportDocument;
            StatusTextBlock.Text = "Отчет по остаткам сформирован и сохранен";
        }

        private void GenerateLowStockReportButton_Click(object sender, RoutedEventArgs e)
        {
            var lowStockProducts = _reportService.GetLowStockProducts(5);
            _lowStockReportDocument = DisplayLowStockReport(lowStockProducts);
            ReportRichTextBox.Document = _lowStockReportDocument;
            StatusTextBlock.Text = "Отчет по товарам с низким запасом сформирован и сохранен";
        }

        private void GenerateCategoryReportButton_Click(object sender, RoutedEventArgs e)
        {
            var categoryReport = _reportService.GenerateCategoryReport();
            _categoryReportDocument = DisplayCategoryReport(categoryReport);
            ReportRichTextBox.Document = _categoryReportDocument;
            StatusTextBlock.Text = "Отчет по категориям сформирован и сохранен";
        }

        private void GenerateStatisticsReportButton_Click(object sender, RoutedEventArgs e)
        {
            var statistics = _reportService.GetInventoryStatistics();
            _statisticsReportDocument = DisplayStatisticsReport(statistics);
            ReportRichTextBox.Document = _statisticsReportDocument;
            StatusTextBlock.Text = "Статистический отчет сформирован и сохранен";
        }

        // Новый метод для очистки отчета
        private void ClearReportButton_Click(object sender, RoutedEventArgs e)
        {
            ReportRichTextBox.Document = CreateEmptyReportDocument("Отчет очищен. Выберите тип отчета для генерации");
            StatusTextBlock.Text = "Отчет очищен";
        }

        // Методы отображения отчетов - возвращают FlowDocument
        private FlowDocument DisplayStockReport(List<Product> products)
        {
            var document = new FlowDocument();

            var reportTitle = new Paragraph(new Run("Отчет по остаткам товаров на складе")
            {
                FontSize = 16,
                FontWeight = FontWeights.Bold
            });
            reportTitle.TextAlignment = TextAlignment.Center;
            document.Blocks.Add(reportTitle);

            document.Blocks.Add(new Paragraph(new Run($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")));
            document.Blocks.Add(new Paragraph(new Run("")));

            var currentCategory = "";
            foreach (var product in products)
            {
                if (product.Category != currentCategory)
                {
                    currentCategory = product.Category;
                    var categoryHeader = new Paragraph(new Run(currentCategory)
                    {
                        FontWeight = FontWeights.Bold,
                        FontSize = 14
                    });
                    document.Blocks.Add(categoryHeader);
                }

                var productInfo = new Paragraph(new Run($"  • {product.Name} - {product.Quantity} шт. - {product.Price:C}"));
                document.Blocks.Add(productInfo);
            }

            var totalValue = _reportService.CalculateTotalInventoryValue();
            var summary = new Paragraph(new Run($"\nОбщая стоимость инвентаря: {totalValue:C}")
            {
                FontWeight = FontWeights.Bold
            });
            document.Blocks.Add(summary);

            return document;
        }

        private FlowDocument DisplayLowStockReport(List<string> lowStockProducts)
        {
            var document = new FlowDocument();

            var reportTitle = new Paragraph(new Run("Товары с низким запасом")
            {
                FontSize = 16,
                FontWeight = FontWeights.Bold
            });
            reportTitle.TextAlignment = TextAlignment.Center;
            document.Blocks.Add(reportTitle);

            document.Blocks.Add(new Paragraph(new Run($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")));
            document.Blocks.Add(new Paragraph(new Run("Порог низкого запаса: 5 единиц")));
            document.Blocks.Add(new Paragraph(new Run("")));

            if (lowStockProducts.Any())
            {
                foreach (var product in lowStockProducts)
                {
                    var productInfo = new Paragraph(new Run($"  • {product}"));
                    document.Blocks.Add(productInfo);
                }

                var warning = new Paragraph(new Run("\nВнимание! Необходимо пополнить запасы этих товаров.")
                {
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Red
                });
                document.Blocks.Add(warning);
            }
            else
            {
                var noProducts = new Paragraph(new Run("Нет товаров с низким запасом.")
                {
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Green
                });
                document.Blocks.Add(noProducts);
            }

            return document;
        }

        private FlowDocument DisplayCategoryReport(Dictionary<string, List<Product>> categoryReport)
        {
            var document = new FlowDocument();

            var reportTitle = new Paragraph(new Run("Отчет по товарам по категориям")
            {
                FontSize = 16,
                FontWeight = FontWeights.Bold
            });
            reportTitle.TextAlignment = TextAlignment.Center;
            document.Blocks.Add(reportTitle);

            document.Blocks.Add(new Paragraph(new Run($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")));
            document.Blocks.Add(new Paragraph(new Run("")));

            foreach (var category in categoryReport)
            {
                var categoryHeader = new Paragraph(new Run($"{category.Key} (всего товаров: {category.Value.Count})")
                {
                    FontWeight = FontWeights.Bold,
                    FontSize = 14,
                    Foreground = Brushes.DarkBlue
                });
                document.Blocks.Add(categoryHeader);

                foreach (var product in category.Value)
                {
                    var productInfo = new Paragraph(new Run($"  • {product.Name} - {product.Quantity} шт. × {product.Price:C} = {product.Price * product.Quantity:C}"));
                    document.Blocks.Add(productInfo);
                }
                document.Blocks.Add(new Paragraph(new Run("")));
            }

            return document;
        }

        private FlowDocument DisplayStatisticsReport(InventoryStatistics statistics)
        {
            var document = new FlowDocument();

            var reportTitle = new Paragraph(new Run("Статистика склада")
            {
                FontSize = 16,
                FontWeight = FontWeights.Bold
            });
            reportTitle.TextAlignment = TextAlignment.Center;
            document.Blocks.Add(reportTitle);

            document.Blocks.Add(new Paragraph(new Run($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")));
            document.Blocks.Add(new Paragraph(new Run("")));

            var stats = new List<string>
            {
                $"Общее количество товаров: {statistics.TotalProducts}",
                $"Общее количество единиц: {statistics.TotalQuantity}",
                $"Общая стоимость инвентаря: {statistics.TotalValue:C}",
                $"Количество категорий: {statistics.CategoryCount}",
                $"Товаров с низким запасом: {statistics.LowStockProductsCount}"
            };

            foreach (var stat in stats)
            {
                document.Blocks.Add(new Paragraph(new Run($"  • {stat}")));
            }

            document.Blocks.Add(new Paragraph(new Run("")));

            if (statistics.MostExpensiveProduct != null)
            {
                var expensiveProduct = new Paragraph(new Run($"Самый дорогой товар: {statistics.MostExpensiveProduct.Name} - {statistics.MostExpensiveProduct.Price:C}")
                {
                    FontWeight = FontWeights.Bold
                });
                document.Blocks.Add(expensiveProduct);
            }

            if (statistics.MostStockedProduct != null)
            {
                var stockedProduct = new Paragraph(new Run($"Товар с наибольшим запасом: {statistics.MostStockedProduct.Name} - {statistics.MostStockedProduct.Quantity} шт.")
                {
                    FontWeight = FontWeights.Bold
                });
                document.Blocks.Add(stockedProduct);
            }

            return document;
        }
    }
}