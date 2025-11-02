using MiniStoreRefactored.Domain;

namespace MiniStoreRefactored.Infrastructure
{
    public class CardPayment : IPaymentMethod
    {
        public bool Charge(decimal amount)
        {
            Console.WriteLine($"[CARD] Pagado {amount:C}");
            return true;
        }
    }

    public class CashPayment : IPaymentMethod
    {
        public bool Charge(decimal amount)
        {
            Console.WriteLine($"[CASH] Registrado {amount:C}");
            return true;
        }
    }

    public class CryptoPayment : IPaymentMethod
    {
        public bool Charge(decimal amount)
        {
            var roundedAmount = Math.Round(amount, 0);
            if (Math.Abs(amount - roundedAmount) > 0.01m)
            {
                Console.WriteLine($"[CRYPTO] Monto ajustado de {amount:C} a {roundedAmount:C}");
            }
            Console.WriteLine($"[CRYPTO] Hash ok por {roundedAmount:C}");
            return true;
        }
    }
}
