using System;

namespace Domain.Models
{
    public class OrderItem
    {
        public int Id { get; private set; }

        public int OrderId { get; private set; }

        public Order? Order { get; private set; }

        public int ProductId { get; private set; }

        public string ProductName { get; private set; } = string.Empty;

        public decimal UnitPrice { get; private set; }

        public int Quantity { get; private set; }

        private OrderItem() { }

        public OrderItem(
            int orderId,
            int productId,
            string productName,
            decimal unitPrice,
            int quantity)
        {
            if (orderId <= 0)
                throw new ArgumentException("Invalid order ID.");

            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be empty.");

            if (unitPrice <= 0)
                throw new ArgumentException("Unit price must be positive.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            OrderId = orderId;
            ProductId = productId;
            ProductName = productName.Trim();
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public decimal GetLineTotal() => UnitPrice * Quantity;
    }
}
