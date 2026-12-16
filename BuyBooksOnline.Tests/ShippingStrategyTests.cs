using Xunit;
using BuyBooksOnline.Web.Patterns.Behavioral;

namespace BuyBooksOnline.Tests
{
    public class ShippingStrategyTests
    {
        [Theory]
        [InlineData(0, 5.00)]
        [InlineData(100, 5.00)]
        public void StandardShippingStrategy_CalculatesFee(decimal subtotal, decimal expected)
        {
            var strategy = new StandardShippingStrategy();
            Assert.Equal(expected, strategy.CalculateShipping(subtotal));
        }

        [Theory]
        [InlineData(0, 15.00)]
        [InlineData(100, 15.00)]
        public void ExpressShippingStrategy_CalculatesFee(decimal subtotal, decimal expected)
        {
            var strategy = new ExpressShippingStrategy();
            Assert.Equal(expected, strategy.CalculateShipping(subtotal));
        }

        [Theory]
        [InlineData(0, 2.50)]
        [InlineData(100, 2.50)]
        public void StudentDiscountStrategy_CalculatesFee(decimal subtotal, decimal expected)
        {
            var strategy = new StudentDiscountStrategy();
            Assert.Equal(expected, strategy.CalculateShipping(subtotal));
        }
    }
}
