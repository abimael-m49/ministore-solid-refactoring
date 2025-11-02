namespace MiniStoreRefactored.Domain
{
    // Interfaces para pagos
    public interface IPaymentMethod
    {
        bool Charge(decimal amount);
    }

    // Interfaces para envíos
    public interface IShippingMethod
    {
        decimal CalculateCost(decimal totalWeightKg, decimal subtotal);
        void Ship(string address, decimal totalWeightKg);
    }

    // Interfaces para promociones
    public interface IPromotionStrategy
    {
        decimal ApplyDiscount(decimal subtotal);
        string Name { get; }
    }

    // Interfaces para notificaciones (ISP - segregadas)
    public interface IEmailNotifier
    {
        void SendEmail(string to, string subject, string body);
    }

    public interface IPushNotifier
    {
        void SendPush(string deviceId, string message);
    }

    // Interfaces para repositorios
    public interface IOrderRepository
    {
        void Save(Order order);
        Order? GetById(string id);
        List<Order> GetAll();
    }

    public interface ICustomerRepository
    {
        void Add(Customer customer);
        Customer? GetById(string id);
        List<Customer> GetAll();
    }

    public interface IProductRepository
    {
        void AddRange(List<Product> products);
        Product? GetBySku(string sku);
        List<Product> GetAll();
    }
}
