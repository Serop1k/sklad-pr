using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sklad
{
    public interface IReportService
    {
        List<Product> GenerateStockReport();
        decimal CalculateTotalInventoryValue();
        List<string> GetLowStockProducts(int threshold = 5);
        Dictionary<string, List<Product>> GenerateCategoryReport();
        InventoryStatistics GetInventoryStatistics();
    }

    public class InventoryStatistics
    {
        public int TotalProducts { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public int CategoryCount { get; set; }
        public int LowStockProductsCount { get; set; }
        public Product MostExpensiveProduct { get; set; }
        public Product MostStockedProduct { get; set; }
    }
}
