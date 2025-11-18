using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sklad
{
    public class ProductRepository : IProductRepository
    {
        private List<Product> _products;
        private int _nextId = 1;

        public ProductRepository()
        {
            _products = new List<Product>();
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            AddProduct(new Product
            {
                Name = "Ноутбук Dell XPS 13",
                Description = "13-дюймовый ультрабук с процессором Intel Core i7",
                Price = 1299.99m,
                Quantity = 8,
                Category = "Электроника",
                CreatedDate = DateTime.Now.AddDays(-10)
            });

            AddProduct(new Product
            {
                Name = "Мышь беспроводная Logitech MX",
                Description = "Беспроводная оптическая мышь с эргономичным дизайном",
                Price = 79.99m,
                Quantity = 3,
                Category = "Электроника",
                CreatedDate = DateTime.Now.AddDays(-5)
            });

            AddProduct(new Product
            {
                Name = "Офисный стул ErgoComfort",
                Description = "Эргономичное офисное кресло с поддержкой спины",
                Price = 299.99m,
                Quantity = 4,
                Category = "Мебель",
                CreatedDate = DateTime.Now.AddDays(-15)
            });

            AddProduct(new Product
            {
                Name = "Клавиатура механическая",
                Description = "Механическая клавиатура с подсветкой RGB",
                Price = 149.99m,
                Quantity = 12,
                Category = "Электроника",
                CreatedDate = DateTime.Now.AddDays(-3)
            });

            AddProduct(new Product
            {
                Name = "Монитор 27 дюймов",
                Description = "4K монитор с IPS матрицей",
                Price = 399.99m,
                Quantity = 6,
                Category = "Электроника",
                CreatedDate = DateTime.Now.AddDays(-7)
            });

            AddProduct(new Product
            {
                Name = "Офисный стол",
                Description = "Деревянный стол с ящиками",
                Price = 199.99m,
                Quantity = 2,
                Category = "Мебель",
                CreatedDate = DateTime.Now.AddDays(-20)
            });
        }

        public void AddProduct(Product product)
        {
            product.Id = _nextId++;
            product.CreatedDate = DateTime.Now;
            _products.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.Quantity = product.Quantity;
                existingProduct.Category = product.Category;
            }
        }

        public void DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }

        public Product GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> GetAllProducts()
        {
            return _products.ToList();
        }

        public List<Product> GetProductsByCategory(string category)
        {
            return _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<string> GetAllCategories()
        {
            return _products.Select(p => p.Category)
                           .Distinct()
                           .OrderBy(c => c)
                           .ToList();
        }
        public List<Product> SearchProducts(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllProducts();

            return _products.Where(p =>
                p.Name.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.Description.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.Category.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }
    }
}
