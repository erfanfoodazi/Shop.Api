using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    public class Order
    {
        public int Id { get; private set; }

        public int UserId { get; private set; }

        public decimal TotalPrice { get; private set; }

        public OrderStatus Status { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public ICollection<OrderItem> Items { get; private set; }
            = new List<OrderItem>();

        private Order() { }

        public Order(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            UserId = userId;
            Status = OrderStatus.Pending;
            CreatedAt = DateTime.UtcNow;
            TotalPrice = 0;
        }

        public void AddItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            Items.Add(item);
            RecalculateTotal();
        }

        public void RemoveItem(int orderItemId)
        {
            var item = Items.FirstOrDefault(i => i.Id == orderItemId);
            if (item != null)
            {
                Items.Remove(item);
                RecalculateTotal();
            }
        }

        public void RecalculateTotal()
        {
            TotalPrice = Items.Sum(i => i.UnitPrice * i.Quantity);
        }

        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Only pending orders can be confirmed.");

            if (!Items.Any())
                throw new InvalidOperationException("Order must have at least one item.");

            Status = OrderStatus.Paid;
        }

        public void Ship()
        {
            if (Status != OrderStatus.Paid)
                throw new InvalidOperationException("Only paid orders can be shipped.");

            Status = OrderStatus.Shipped;
        }

        public void Deliver()
        {
            if (Status != OrderStatus.Shipped)
                throw new InvalidOperationException("Only shipped orders can be delivered.");

            Status = OrderStatus.Delivered;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Delivered || Status == OrderStatus.Cancelled)
                throw new InvalidOperationException("Order cannot be cancelled.");

            Status = OrderStatus.Cancelled;
        }
    }
}
