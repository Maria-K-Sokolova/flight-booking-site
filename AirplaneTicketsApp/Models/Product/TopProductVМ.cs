namespace AirplaneTicketsApp.Models.Product
{
    public class TopProductVМ
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = null!;
        public string Picture { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public int TotalSoldQuantity { get; set; }
        public decimal PriceAfterDiscount => Price - Price * Discount / 100;

    }
}
