using AirplaneTicketsApp.Core.Contracts;
using AirplaneTicketsApp.Infrastructure.Data.Domain;
using AirplaneTicketsApp.Models.Favorite;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AirplaneTicketsApp.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly IProductService _productService;
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IProductService productService, IFavoriteService favoriteService)
        {
            _productService = productService;
            _favoriteService = favoriteService;
        }

        // GET: FavoriteController
        [Authorize(Roles = "Administrator")]
        public ActionResult Index()
        {
            List<FavoriteIndexVM> favorites = _favoriteService.GetFavorites()
                .Select(x => new FavoriteIndexVM
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    User = x.User.UserName,
                    ProductId = x.ProductId,
                    Product = x.Product.ProductName,
                    Picture = x.Product.Picture,
                    Price = x.Product.Price,
                    Discount = x.Product.Discount,
                }).ToList();
            return View(favorites);
        }

        // GET: FavoriteController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: FavoriteController/Create
        public ActionResult Create(int id)
        {
            Product product = _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }

            FavoriteCreateVM favorites = new FavoriteCreateVM()
            {
                ProductId = product.Id,
                ProductName = product.ProductName,
                QuantityInStock = product.Quantity,
                Price = product.Price,
                Discount = product.Discount,
                Picture = product.Picture,

                BrandName = product.Brand.BrandName,
                CategoryName = product.Category.CategoryName,
                FromAirport = product.FromAirport,
                ToAirport = product.ToAirport,
                DepartureTime = product.DepartureTime,
                ReturnTime = product.ReturnTime,
                Quantity = product.Quantity
            };
            return View(favorites);
        }

        // POST: FavoriteController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FavoriteCreateVM bindingModel)
        {
            string currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var product = this._productService.GetProductById(bindingModel.ProductId);
            if (currentUserId == null)
            {
                return RedirectToAction("Denied", "Order");
            }
            if (ModelState.IsValid)
            {
                _favoriteService.Create(bindingModel.ProductId, currentUserId);
            }
            return this.RedirectToAction("Index", "Product");
        }

        // GET: FavoriteController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: FavoriteController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FavoriteController/Delete/5
        public ActionResult Delete(int id)
        {
            Favorite item = _favoriteService.GetFavoriteById(id);
            if (item == null)
            {
                return NotFound();
            }
            FavoriteDeleteVM favorite = new FavoriteDeleteVM()
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                Picture = item.Product.Picture,
                QuantityInStock = item.Product.Quantity,
                Price = item.Product.Price,
                Discount = item.Product.Discount,

                BrandName = item.Product.Brand.BrandName,
                CategoryName = item.Product.Category.CategoryName,
                FromAirport = item.Product.FromAirport,
                ToAirport = item.Product.ToAirport,
                DepartureTime = item.Product.DepartureTime,
                ReturnTime = item.Product.ReturnTime,
                Quantity = item.Product.Quantity
            };
            return View(favorite);
        }

        // POST: FavoriteController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var deleted = _favoriteService.RemoveById(id);

            if (deleted)
            {
                return this.RedirectToAction("MyFavorites");
            }
            else
            {
                return View();
            }
        }

        public ActionResult MyFavorites()
        {
            string currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            List<FavoriteIndexVM> favorites = _favoriteService.GetFavoritesByUser(currentUserId)
                .Select(x => new FavoriteIndexVM
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    User = x.User.UserName,
                    ProductId = x.ProductId,
                    Product = x.Product.ProductName,
                    Picture = x.Product.Picture,
                    Quantity = x.Product.Quantity,
                    Price = x.Product.Price,
                    Discount = x.Product.Discount
                }).ToList();
            return View(favorites);
        }
    }
}
