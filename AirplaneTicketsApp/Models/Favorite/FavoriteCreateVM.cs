using System.ComponentModel.DataAnnotations;

namespace AirplaneTicketsApp.Models.Favorite
{
    public class FavoriteCreateVM
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public int QuantityInStock { get; set; }
        public string? Picture { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
       
        public string BrandName { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public string FromAirport { get; set; } = null!;
        public string ToAirport { get; set; } = null!;
        public DateTime DepartureTime { get; set; }
        public DateTime? ReturnTime { get; set; }
        public int Quantity { get; set; }
    }
}
