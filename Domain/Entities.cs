namespace MiniStoreRefactored.Domain
{
    public class Product
    {
        public string Sku { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public decimal WeightKg { get; set; }
    }

    public class Customer
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
    }

    public class Order
    {
        public string Id { get; set; } = "";
        public string CustomerId { get; set; } = "";
        public List<OrderLine> Lines { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal Shipping { get; set; }
        public decimal Total { get; set; }
        public bool Paid { get; set; }
        public string PaymentType { get; set; } = "";
        public string ShippingType { get; set; } = "";
    }

    public class OrderLine
    {
        public string Sku { get; set; } = "";
        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal WeightKg { get; set; }
    }
}
