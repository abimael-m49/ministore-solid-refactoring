using MiniStoreRefactored.Domain;
using MiniStoreRefactored.Infrastructure;

namespace MiniStoreRefactored.Application
{
    public class PaymentMethodFactory
    {
        public IPaymentMethod Create(string paymentType)
        {
            return paymentType?.ToLower() switch
            {
                "card" => new CardPayment(),
                "cash" => new CashPayment(),
                "crypto" => new CryptoPayment(),
                _ => new CashPayment()
            };
        }
    }

    public class ShippingMethodFactory
    {
        public IShippingMethod Create(string shippingType)
        {
            return shippingType?.ToLower() switch
            {
                "standard" => new StandardShipping(),
                "express" => new ExpressShipping(),
                "drone" => new DroneShipping(),
                _ => new StandardShipping()
            };
        }
    }

    public class PromotionStrategyFactory
    {
        private readonly List<IPromotionStrategy> _strategies;

        public PromotionStrategyFactory()
        {
            _strategies = new List<IPromotionStrategy>
            {
                new StandardPromotion(),
                new BlackFridayPromotion(),
                new VipPromotion(),
                new EmployeePromotion()
            };
        }

        public IPromotionStrategy Create(string? promoCode)
        {
            if (string.IsNullOrWhiteSpace(promoCode))
                return new StandardPromotion();

            var strategy = _strategies.FirstOrDefault(s =>
                s.Name.Equals(promoCode, StringComparison.OrdinalIgnoreCase));

            return strategy ?? new StandardPromotion();
        }
    }
}
