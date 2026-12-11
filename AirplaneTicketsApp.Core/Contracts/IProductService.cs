using AirplaneTicketsApp.Infrastructure.Data.Domain;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirplaneTicketsApp.Core.Contracts
{
    public interface IProductService
    {
        bool Create(string name, int brandId, int categoryId, string picture, string description, int quantity, decimal price, decimal discount, string from, string to, DateTime departureTime, DateTime? returnTime);
        bool Update(int productId, string name, int brandId, int categoryId, string picture, string description, int quantity, decimal price, decimal discount, string from, string to, DateTime departureTime, DateTime? returnTime);
        List<Product> GetProducts();
        Product GetProductById(int productId);
        bool RemoveById(int dogproductId);
        List<Product> GetProducts(string searchStringCategoryName, string searchStringBrandName);
        List<Product> GetTopSellingProducts(int count);

    }
}
