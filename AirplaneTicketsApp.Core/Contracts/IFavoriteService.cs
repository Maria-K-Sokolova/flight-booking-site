using AirplaneTicketsApp.Infrastructure.Data.Domain;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirplaneTicketsApp.Core.Contracts
{
    public interface IFavoriteService
    {
        bool Create(int productId, string userId);

        List<Favorite> GetFavorites();

        List<Favorite> GetFavoritesByUser(string userId);

        Favorite GetFavoriteById(int favoriteId);

        bool RemoveById(int favoriteId);

        bool Update(int favoriteId, int productId, string userId);
    }
}
