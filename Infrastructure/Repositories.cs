using MiniStoreRefactored.Domain;

namespace MiniStoreRefactored.Infrastructure
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();

        public void AddRange(List<Product> products) => _products.AddRange(products);
        public Product? GetBySku(string sku) => _products.FirstOrDefault(p => p.Sku == sku);
        public List<Product> GetAll() => _products;
    }

    public class InMemoryCustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = new();

        public void Add(Customer customer) => _customers.Add(customer);
        public Customer? GetById(string id) => _customers.FirstOrDefault(c => c.Id == id);
        public List<Customer> GetAll() => _customers;
    }

    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();

        public void Save(Order order) => _orders.Add(order);
        public Order? GetById(string id) => _orders.FirstOrDefault(o => o.Id == id);
        public List<Order> GetAll() => _orders;
    }
}
