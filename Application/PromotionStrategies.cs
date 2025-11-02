using MiniStoreRefactored.Domain;

namespace MiniStoreRefactored.Application
{
    public class StandardPromotion : IPromotionStrategy
    {
        public string Name => "standard";
        public decimal ApplyDiscount(decimal subtotal) => subtotal;
    }

    public class BlackFridayPromotion : IPromotionStrategy
    {
        public string Name => "bf";
        public decimal ApplyDiscount(decimal subtotal) => subtotal * 0.7m;
    }

    public class VipPromotion : IPromotionStrategy
    {
        public string Name => "vip";
        public decimal ApplyDiscount(decimal subtotal) => subtotal * 0.85m;
    }

    public class EmployeePromotion : IPromotionStrategy
    {
        public string Name => "employee";
        public decimal ApplyDiscount(decimal subtotal) => subtotal * 0.5m;
    }
}
