namespace BuyBooksOnline.Web.Patterns.Behavioral
{
    /// <summary>
    /// Strategy interface for calculating shipping fees.
    /// </summary>
    public interface IShippingStrategy
    {
        decimal CalculateShipping(decimal orderSubtotal);
    }

    /// <summary>
    /// Standard shipping strategy.
    /// </summary>
    public class StandardShippingStrategy : IShippingStrategy
    {
        public decimal CalculateShipping(decimal orderSubtotal) => 5.00m;
    }

    /// <summary>
    /// Express shipping strategy.
    /// </summary>
    public class ExpressShippingStrategy : IShippingStrategy
    {
        public decimal CalculateShipping(decimal orderSubtotal) => 15.00m;
    }

    /// <summary>
    /// Student discount shipping strategy.
    /// </summary>
    public class StudentDiscountStrategy : IShippingStrategy
    {
        public decimal CalculateShipping(decimal orderSubtotal) => 2.50m;
    }
}
