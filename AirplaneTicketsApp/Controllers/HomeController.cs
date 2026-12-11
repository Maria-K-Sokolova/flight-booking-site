using System.Diagnostics;

using AirplaneTicketsApp.Core.Contracts;
using AirplaneTicketsApp.Models;
using AirplaneTicketsApp.Models.Product;

using Microsoft.AspNetCore.Mvc;

namespace AirplaneTicketsApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _productService;

        public HomeController(ILogger<HomeController> logger, IProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }

        public IActionResult Index()
        {
            var topProducts = _productService.GetTopSellingProducts(3)
            .Select(p => new TopProductVМ
            {
                Id = p.Id,
                ProductName = p.ProductName,
                Picture = p.Picture,
                Price = p.Price,
                Discount = p.Discount,
                TotalSoldQuantity = p.Orders.Sum(o => o.Quantity)
            })
            .ToList();

            return View(topProducts);

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}
