namespace Lamasat_MVC.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Price * Quantity;
        public int Stock { get; set; }
    }

    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();
        public decimal Subtotal => Items.Sum(i => i.Total);
        public decimal Tax => Subtotal * 0.14m;
        public decimal Shipping => Subtotal > 500 ? 0 : 30;
        public decimal Total => Subtotal + Tax + Shipping;
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }
        public int TotalItems => Items.Sum(i => i.Quantity);
    }
}