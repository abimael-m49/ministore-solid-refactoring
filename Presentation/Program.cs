using MiniStoreRefactored.Domain;
using MiniStoreRefactored.Application;
using MiniStoreRefactored.Infrastructure;

namespace MiniStoreRefactored.Presentation
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║   MiniStore - Refactorizado con SOLID             ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");

            // Inyección de dependencias
            IProductRepository productRepo = new InMemoryProductRepository();
            ICustomerRepository customerRepo = new InMemoryCustomerRepository();
            IOrderRepository orderRepo = new InMemoryOrderRepository();
            IEmailNotifier emailNotifier = new ConsoleEmailNotifier();

            var paymentFactory = new PaymentMethodFactory();
            var shippingFactory = new ShippingMethodFactory();
            var promotionFactory = new PromotionStrategyFactory();

            var pricingService = new PricingService();
            var productService = new ProductService(productRepo);
            var customerService = new CustomerService(customerRepo);
            var orderService = new OrderService(
                orderRepo, pricingService, paymentFactory,
                shippingFactory, promotionFactory, emailNotifier);

            productService.SeedProducts();

            while (true)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
                Console.WriteLine("║                    MENÚ PRINCIPAL                  ║");
                Console.WriteLine("╠════════════════════════════════════════════════════╣");
                Console.WriteLine("║ 1) Listar productos                                ║");
                Console.WriteLine("║ 2) Registrar cliente                               ║");
                Console.WriteLine("║ 3) Crear pedido y pagar                            ║");
                Console.WriteLine("║ 4) Listar pedidos                                  ║");
                Console.WriteLine("║ 0) Salir                                           ║");
                Console.WriteLine("╚════════════════════════════════════════════════════╝");
                Console.Write("Opción: ");

                var option = Console.ReadLine();
                if (option == "0") break;

                switch (option)
                {
                    case "1": ListProducts(productService); break;
                    case "2": RegisterCustomer(customerService); break;
                    case "3": CreateOrder(productService, customerService, orderService); break;
                    case "4": ListOrders(orderService); break;
                    default: Console.WriteLine("❌ Opción inválida"); break;
                }
            }

            Console.WriteLine("\n✓ Gracias por usar MiniStore!");
        }

        static void ListProducts(ProductService service)
        {
            Console.WriteLine("\n📦 PRODUCTOS:");
            Console.WriteLine("─────────────────────────────────────────");
            foreach (var p in service.GetAllProducts())
                Console.WriteLine($"  {p.Sku} | {p.Name,-15} | {p.Price,8:C} | {p.WeightKg,4}kg");
        }

        static void RegisterCustomer(CustomerService service)
        {
            Console.WriteLine("\n👤 REGISTRAR CLIENTE");
            Console.Write("Nombre: ");
            var name = Console.ReadLine() ?? "";
            Console.Write("Email: ");
            var email = Console.ReadLine() ?? "";
            Console.Write("Teléfono: ");
            var phone = Console.ReadLine() ?? "";
            service.RegisterCustomer(name, email, phone);
        }

        static void CreateOrder(ProductService pService, CustomerService cService, OrderService oService)
        {
            Console.WriteLine("\n🛒 CREAR PEDIDO");
            Console.Write("ID Cliente: ");
            var cid = Console.ReadLine() ?? "";
            var customer = cService.GetCustomerById(cid);
            if (customer == null) { Console.WriteLine("❌ Cliente no encontrado"); return; }

            Console.Write("SKU Producto: ");
            var sku = Console.ReadLine() ?? "";
            var product = pService.GetProductBySku(sku);
            if (product == null) { Console.WriteLine("❌ Producto no encontrado"); return; }

            Console.Write("Cantidad: ");
            if (!int.TryParse(Console.ReadLine(), out var qty) || qty <= 0)
            { Console.WriteLine("❌ Cantidad inválida"); return; }

            Console.Write("Promo (standard/bf/vip/employee): ");
            var promo = Console.ReadLine();
            Console.Write("Pago (card/cash/crypto): ");
            var payment = Console.ReadLine() ?? "cash";
            Console.Write("Envío (standard/express/drone): ");
            var shipping = Console.ReadLine() ?? "standard";

            oService.CreateAndProcessOrder(customer, product, qty, promo, payment, shipping);
        }

        static void ListOrders(OrderService service)
        {
            Console.WriteLine("\n📋 PEDIDOS:");
            Console.WriteLine("─────────────────────────────────────────");
            var orders = service.GetAllOrders();
            if (orders.Count == 0) { Console.WriteLine("  (Sin pedidos)"); return; }
            foreach (var o in orders)
            {
                Console.WriteLine($"  {o.Id} | Cliente: {o.CustomerId}");
                Console.WriteLine($"  Subtotal: {o.Subtotal:C} | Envío: {o.Shipping:C} | Total: {o.Total:C}");
                Console.WriteLine($"  Pagado: {(o.Paid ? "✓" : "❌")}");
                Console.WriteLine("  ─────────────────────────────────────────");
            }
        }
    }
}
