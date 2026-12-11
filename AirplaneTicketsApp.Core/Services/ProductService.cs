using AirplaneTicketsApp.Core.Contracts;
using AirplaneTicketsApp.Infrastructure.Data;
using AirplaneTicketsApp.Infrastructure.Data.Domain;

using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirplaneTicketsApp.Core.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool Create(string name, int brandId, int categoryId, string picture, string description, int quantity, decimal price, decimal discount, string from, string to, DateTime departureTime, DateTime? returnTime)
        {
            Product item = new Product
            {
                ProductName = name,
                Brand = _context.Brands.Find(brandId),
                Category = _context.Categories.Find(categoryId),
                Picture = picture,
                Description = description,
                Quantity = quantity,
                Price = price,
                Discount = discount,
                FromAirport = from,
                ToAirport = to,
                DepartureTime = departureTime,
                ReturnTime = returnTime
            };

            _context.Products.Add(item);
            return _context.SaveChanges() != 0;
        }

        public Product GetProductById(int productId)
        {
            return _context.Products.Find(productId);
        }

        public List<Product> GetProducts()
        {
            List<Product> products = _context.Products.ToList();
            return products;
        }

        public List<Product> GetProducts(string searchStringCategoryName, string searchStringBrandName)
        {
            List<Product> products = _context.Products.ToList();
            if (!String.IsNullOrEmpty(searchStringCategoryName) && !String.IsNullOrEmpty(searchStringBrandName))
            {
                products = products.Where(x => x.Category.CategoryName.ToLower().Contains(searchStringCategoryName.ToLower()) && x.Brand.BrandName.ToLower().Contains(searchStringBrandName.ToLower())).ToList();
            }
            else if (!String.IsNullOrEmpty(searchStringCategoryName))
            {
                products = products.Where(x => x.Category.CategoryName.ToLower().Contains(searchStringCategoryName.ToLower())).ToList();
            }
            else if (!String.IsNullOrEmpty(searchStringBrandName))
            {
                products = products.Where(x => x.Brand.BrandName.ToLower().Contains(searchStringBrandName.ToLower())).ToList();
            }
            return products;
        }

        public bool RemoveById(int productId)
        {
            var product = GetProductById(productId);
            if (product == default(Product))
            {
                return false;
            }
            _context.Remove(product);
            return _context.SaveChanges() != 0;
        }

        public bool Update(int productId, string name, int brandId, int categoryId, string picture, string description, int quantity, decimal price, decimal discount, string from, string to, DateTime departureTime, DateTime? returnTime)
        {
            var product = GetProductById(productId);
            if (product == default(Product))
            {
                return false;
            }
            product.ProductName = name;

            product.Brand = _context.Brands.Find(brandId);
            product.Category = _context.Categories.Find(categoryId);

            product.Picture = picture;
            product.Description = description;
            product.Quantity = quantity;
            product.Price = price;
            product.Discount = discount;
            product.FromAirport = from;
            product.ToAirport = to;
            product.DepartureTime = departureTime;
            product.ReturnTime = returnTime;
            _context.Update(product);
            return _context.SaveChanges() != 0;
        }
        public List<Product> GetTopSellingProducts(int top = 3)
        {
            return _context.Products
                .Include(p => p.Orders) // load orders for each product
                .OrderByDescending(p => p.Orders.Sum(o => o.Quantity))
                .Take(top)
                .ToList();
        }
    }
}
