using MiniStoreRefactored.Domain;

namespace MiniStoreRefactored.Infrastructure
{
    public class StandardShipping : IShippingMethod
    {
        public decimal CalculateCost(decimal totalWeightKg, decimal subtotal)
        {
            return totalWeightKg <= 5 ? 25 : 50;
        }

        public void Ship(string address, decimal totalWeightKg)
        {
            Console.WriteLine($"[SHIP] Standard a {address} ({totalWeightKg}kg)");
        }
    }

    public class ExpressShipping : IShippingMethod
    {
        public decimal CalculateCost(decimal totalWeightKg, decimal subtotal)
        {
            return 60;
        }

        public void Ship(string address, decimal totalWeightKg)
        {
            Console.WriteLine($"[SHIP] Express a {address} ({totalWeightKg}kg)");
        }
    }

    public class DroneShipping : IShippingMethod
    {
        private const decimal MaxWeightKg = 2.0m;

        public decimal CalculateCost(decimal totalWeightKg, decimal subtotal)
        {
            if (totalWeightKg > MaxWeightKg)
                throw new InvalidOperationException($"Drone no soporta más de {MaxWeightKg}kg");
            return 100;
        }

        public void Ship(string address, decimal totalWeightKg)
        {
            if (totalWeightKg > MaxWeightKg)
                throw new InvalidOperationException($"Drone no soporta más de {MaxWeightKg}kg");
            Console.WriteLine($"[SHIP] Drone a {address} ({totalWeightKg}kg)");
        }
    }
}
