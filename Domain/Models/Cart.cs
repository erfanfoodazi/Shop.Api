using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Models
{
    public class Cart
    {
        public int Id { get; private set; }

        public int UserId { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        public ICollection<CartItem> Items { get; private set; }
            = new List<CartItem>();

        private Cart() { }

        public Cart(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            UserId = userId;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddItem(CartItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            var existing = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (existing != null)
            {
                existing.IncreaseQuantity(item.Quantity);
            }
            else
            {
                Items.Add(item);
            }

            UpdatedAt = DateTime.UtcNow;
        }

        public void RemoveItem(int productId)
        {
            var item = Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                Items.Remove(item);
                UpdatedAt = DateTime.UtcNow;
            }
        }

        public void Clear()
        {
            Items.Clear();
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
