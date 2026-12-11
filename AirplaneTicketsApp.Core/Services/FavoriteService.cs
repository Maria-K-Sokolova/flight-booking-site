using AirplaneTicketsApp.Core.Contracts;
using AirplaneTicketsApp.Infrastructure.Data;
using AirplaneTicketsApp.Infrastructure.Data.Domain;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirplaneTicketsApp.Core.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ApplicationDbContext _context;
        private readonly IProductService _productService;

        public FavoriteService(ApplicationDbContext context, IProductService productService)
        {
            _context = context;
            _productService = productService;
        }

        public bool Create(int productId, string userId)
        {
            var existing = _context.Favorites
                .FirstOrDefault(x => x.ProductId == productId && x.UserId == userId);

            if (existing != null)
            {
                return false;
            }

            var product = this._context.Products.SingleOrDefault(x => x.Id == productId);

            if (product == null)
            {
                return false;
            }

            //create new Favorite
            Favorite item = new Favorite
            {
                ProductId = productId,
                UserId = userId,
            };

            //reflect changes in collections
            this._context.Add(item);

            //save changes to db
            return _context.SaveChanges() != 0;
        }

        public Favorite GetFavoriteById(int favoriteId)
        {
            return _context.Favorites.Find(favoriteId);
        }

        public List<Favorite> GetFavorites()
        {
            return _context.Favorites.OrderByDescending(x => x.ProductId).ToList();
        }

        public List<Favorite> GetFavoritesByUser(string userId)
        {
            return _context.Favorites.Where(x => x.UserId == userId)
                .OrderByDescending(x => x.ProductId).ToList();
        }

        public bool RemoveById(int favoriteId)
        {
            var favorite = GetFavoriteById(favoriteId);
            if (favorite == default(Favorite))
            {
                return false;
            }
            _context.Remove(favorite);
            return _context.SaveChanges() != 0;
        }

        public bool Update(int favoriteId, int productId, string userId)
        {
            throw new NotImplementedException();
        }
    }
}
