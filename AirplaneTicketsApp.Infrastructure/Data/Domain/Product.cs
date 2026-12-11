using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirplaneTicketsApp.Infrastructure.Data.Domain
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(30)]
        public string ProductName { get; set; } = null!;
        [Required]
        public int BrandId { get; set; }
        public virtual Brand Brand { get; set; } = null;
        [Required]
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } =
        null!;
        public string Picture { get; set; } = null!;
        public string Description { get; set; } = null!;
        [Range(0, 5000)]
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        [Required]
        [MaxLength(100)]
        public string FromAirport { get; set; } = null!;
        [Required]
        [MaxLength(100)]
        public string ToAirport { get; set; } = null!;
        [Required]
        public DateTime DepartureTime { get; set; }
        public DateTime? ReturnTime { get; set; }  
        public virtual IEnumerable<Order> Orders { get; set; } = new List<Order>();
        public virtual IEnumerable<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
