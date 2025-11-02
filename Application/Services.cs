using MiniStoreRefactored.Domain;

namespace MiniStoreRefactored.Application
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public void SeedProducts()
        {
            var products = new List<Product>
            {
                new() { Sku = "P1", Name = "Mouse", Price = 100m, WeightKg = 0.2m },
                new() { Sku = "P2", Name = "Teclado", Price = 300m, WeightKg = 0.8m },
                new() { Sku = "P3", Name = "Laptop", Price = 6000m, WeightKg = 2.5m }
            };
            _productRepository.AddRange(products);
        }

        public List<Product> GetAllProducts() => _productRepository.GetAll();
        public Product? GetProductBySku(string sku) => _productRepository.GetBySku(sku);
    }

    public class CustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public void RegisterCustomer(string name, string email, string phone)
        {
            var customer = new Customer
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = name,
                Email = email,
                Phone = phone
            };
            _customerRepository.Add(customer);
            Console.WriteLine($"Cliente registrado: {customer.Name} ({customer.Id})");
        }

        public Customer? GetCustomerById(string id) => _customerRepository.GetById(id);
        public List<Customer> GetAllCustomers() => _customerRepository.GetAll();
    }

    public class PricingService
    {
        public decimal CalculateSubtotal(List<OrderLine> lines)
        {
            return lines.Sum(l => l.UnitPrice * l.Qty);
        }

        public decimal CalculateTotalWeight(List<OrderLine> lines)
        {
            return lines.Sum(l => l.WeightKg * l.Qty);
        }
    }

    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly PricingService _pricingService;
        private readonly PaymentMethodFactory _paymentFactory;
        private readonly ShippingMethodFactory _shippingFactory;
        private readonly PromotionStrategyFactory _promotionFactory;
        private readonly IEmailNotifier _emailNotifier;

        public OrderService(
            IOrderRepository orderRepository,
            PricingService pricingService,
            PaymentMethodFactory paymentFactory,
            ShippingMethodFactory shippingFactory,
            PromotionStrategyFactory promotionFactory,
            IEmailNotifier emailNotifier)
        {
            _orderRepository = orderRepository;
            _pricingService = pricingService;
            _paymentFactory = paymentFactory;
            _shippingFactory = shippingFactory;
            _promotionFactory = promotionFactory;
            _emailNotifier = emailNotifier;
        }

        public void CreateAndProcessOrder(
            Customer customer,
            Product product,
            int quantity,
            string? promoCode,
            string paymentType,
            string shippingType)
        {
            try
            {
                var order = new Order
                {
                    Id = Guid.NewGuid().ToString("N"),
                    CustomerId = customer.Id,
                    PaymentType = paymentType,
                    ShippingType = shippingType
                };

                order.Lines.Add(new OrderLine
                {
                    Sku = product.Sku,
                    Qty = quantity,
                    UnitPrice = product.Price,
                    WeightKg = product.WeightKg
                });

                order.Subtotal = _pricingService.CalculateSubtotal(order.Lines);
                
                var promotion = _promotionFactory.Create(promoCode);
                order.Subtotal = promotion.ApplyDiscount(order.Subtotal);

                var totalWeight = _pricingService.CalculateTotalWeight(order.Lines);
                var shippingMethod = _shippingFactory.Create(shippingType);

                try
                {
                    order.Shipping = shippingMethod.CalculateCost(totalWeight, order.Subtotal);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"[ERROR] {ex.Message}");
                    return;
                }

                var paymentMethod = _paymentFactory.Create(paymentType);
                var totalAmount = order.Subtotal + order.Shipping;

                if (!paymentMethod.Charge(totalAmount))
                {
                    Console.WriteLine("[ERROR] Pago rechazado.");
                    return;
                }

                try
                {
                    shippingMethod.Ship("Zona 10, Ciudad", totalWeight);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"[ERROR] {ex.Message}");
                    return;
                }

                order.Total = totalAmount;
                order.Paid = true;

                _orderRepository.Save(order);
                _emailNotifier.SendEmail(customer.Email, "Pedido confirmado", $"Total: {order.Total:C}");

                Console.WriteLine($"✓ Pedido {order.Id} creado. Total: {order.Total:C}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }

        public List<Order> GetAllOrders() => _orderRepository.GetAll();
    }
}
