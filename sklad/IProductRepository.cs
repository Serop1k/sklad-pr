using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sklad
{
    public interface IProductRepository
    {
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);
        Product GetProductById(int id);
        List<Product> GetAllProducts();
        List<Product> GetProductsByCategory(string category);
        List<string> GetAllCategories();
        List<Product> SearchProducts(string searchTerm);
    }
}
