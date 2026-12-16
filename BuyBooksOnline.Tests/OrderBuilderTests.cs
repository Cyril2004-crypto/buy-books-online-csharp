using Xunit;
// Change the namespace import to match the actual namespace in OrderBuilder.cs
using BuyBooksOnline.Web.Patterns.Creational; // Corrected namespace for OrderBuilder
using BuyBooksOnline.Web.Models;
using System;

namespace BuyBooksOnline.Tests
{
    public class OrderBuilderTests
    {
        [Fact]
        public void Build_ThrowsException_WhenCustomerIdNotSet()
        {
            var builder = new OrderBuilder();
            builder.SetShippingDetails("Name", "Addr1", null, "City", null, null, "US");
            builder.AddItem(Guid.NewGuid(), 1, 10m);

            Assert.Throws<InvalidOperationException>(() => builder.Build());
        }

        [Fact]
        public void Build_ThrowsException_WhenNoItemsAdded()
        {
            var builder = new OrderBuilder();
            builder.SetCustomerId(Guid.NewGuid());
            builder.SetShippingDetails("Name", "Addr1", null, "City", null, null, "US");

            Assert.Throws<InvalidOperationException>(() => builder.Build());
        }

        [Fact]
        public void Build_ThrowsException_WhenShippingDetailsMissing()
        {
            var builder = new OrderBuilder();
            builder.SetCustomerId(Guid.NewGuid());
            builder.AddItem(Guid.NewGuid(), 1, 10m);

            Assert.Throws<InvalidOperationException>(() => builder.Build());
        }

        [Fact]
        public void Build_ReturnsOrder_WhenAllFieldsSet()
        {
            var builder = new OrderBuilder();
            var customerId = Guid.NewGuid();
            var bookId = Guid.NewGuid();

            builder.SetCustomerId(customerId)
                   .AddItem(bookId, 2, 15m)
                   .SetShippingDetails("Jane Doe", "123 Main", null, "Townsville", null, "12345", "US");

            var order = builder.Build();

            Assert.Equal(customerId, order.CustomerId);
            Assert.Equal("Jane Doe", order.ShippingName);
            Assert.Single(order.Items);
            Assert.Equal(bookId, order.Items[0].BookId);
            Assert.Equal(2, order.Items[0].Quantity);
        }
    }
}
