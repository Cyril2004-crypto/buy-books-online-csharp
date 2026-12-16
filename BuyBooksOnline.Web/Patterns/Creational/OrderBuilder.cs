using BuyBooksOnline.Web.Models;
using System;
using System.Collections.Generic;

namespace BuyBooksOnline.Web.Patterns.Creational
{
    public interface IOrderBuilder
    {
        IOrderBuilder SetCustomerId(Guid customerId);
        IOrderBuilder AddItem(Guid bookId, int quantity, decimal unitPrice);
        IOrderBuilder SetShippingDetails(string name, string address1, string? address2, string city, string? region, string? postalCode, string countryCode);
        Order Build();
    }

    public class OrderBuilder : IOrderBuilder
    {
        private Order _order = new();
        private List<OrderItem> _items = new();

        public IOrderBuilder SetCustomerId(Guid customerId)
        {
            _order.CustomerId = customerId;
            return this;
        }

        public IOrderBuilder AddItem(Guid bookId, int quantity, decimal unitPrice)
        {
            _items.Add(new OrderItem { BookId = bookId, Quantity = quantity, UnitPrice = unitPrice });
            return this;
        }

        public IOrderBuilder SetShippingDetails(string name, string address1, string? address2, string city, string? region, string? postalCode, string countryCode)
        {
            _order.ShippingName = name;
            _order.ShippingAddressLine1 = address1;
            _order.ShippingAddressLine2 = address2;
            _order.ShippingCity = city;
            _order.ShippingRegion = region;
            _order.ShippingPostalCode = postalCode;
            _order.ShippingCountryCode = countryCode;
            return this;
        }

        public Order Build()
        {
            if (_order.CustomerId == Guid.Empty)
                throw new InvalidOperationException("CustomerId must be set.");
            if (_items.Count == 0)
                throw new InvalidOperationException("At least one order item is required.");
            if (string.IsNullOrWhiteSpace(_order.ShippingName) ||
                string.IsNullOrWhiteSpace(_order.ShippingAddressLine1) ||
                string.IsNullOrWhiteSpace(_order.ShippingCity) ||
                string.IsNullOrWhiteSpace(_order.ShippingCountryCode))
                throw new InvalidOperationException("Shipping details are incomplete.");

            _order.Items = new List<OrderItem>(_items);
            return _order;
        }
    }
}
