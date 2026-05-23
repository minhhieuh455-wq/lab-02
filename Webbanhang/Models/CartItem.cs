namespace Webbanhang.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // Cần thuộc tính này để View tính toán tổng tiền
        public decimal TotalPrice => Price * Quantity;
    }
}