using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sklad
{
    public class ReportService : IReportService
    {
        private readonly IProductRepository _productRepository;

        public ReportService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public List<Product> GenerateStockReport()
        {
            return _productRepository.GetAllProducts()
                .OrderBy(p => p.Category)
                .ThenBy(p => p.Name)
                .ToList();
        }

        public decimal CalculateTotalInventoryValue()
        {
            return _productRepository.GetAllProducts()
                .Sum(p => p.Price * p.Quantity);
        }

        public List<string> GetLowStockProducts(int threshold = 5)
        {
            var lowStockProducts = _productRepository.GetAllProducts()
                .Where(p => p.Quantity <= threshold)
                .OrderBy(p => p.Quantity)
                .ThenBy(p => p.Name)
                .Select(p => $"{p.Name} (Остаток: {p.Quantity}, Минимум: {threshold})")
                .ToList();

            return lowStockProducts;
        }

        public Dictionary<string, List<Product>> GenerateCategoryReport()
        {
            return _productRepository.GetAllProducts()
                .GroupBy(p => p.Category)
                .OrderBy(g => g.Key)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(p => p.Name).ToList()
                );
        }

        public InventoryStatistics GetInventoryStatistics()
        {
            var products = _productRepository.GetAllProducts();

            if (!products.Any())
            {
                return new InventoryStatistics();
            }

            return new InventoryStatistics
            {
                TotalProducts = products.Count,
                TotalQuantity = products.Sum(p => p.Quantity),
                TotalValue = products.Sum(p => p.Price * p.Quantity),
                CategoryCount = products.Select(p => p.Category).Distinct().Count(),
                LowStockProductsCount = products.Count(p => p.Quantity <= 5),
                MostExpensiveProduct = products.OrderByDescending(p => p.Price).FirstOrDefault(),
                MostStockedProduct = products.OrderByDescending(p => p.Quantity).FirstOrDefault()
            };
        }
    }
}