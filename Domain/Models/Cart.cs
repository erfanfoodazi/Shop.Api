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

        public void AddItem(int productId, int quantity)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            var existing = Items.FirstOrDefault(
                i => i.ProductId == productId);

            if (existing != null)
            {
                existing.IncreaseQuantity(quantity);
            }
            else
            {
                Items.Add(new CartItem(productId, quantity));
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
        public void DecreaseItemQuantity(int productId, int quantity)
        {
            var item = Items.FirstOrDefault(i => i.ProductId == productId);

            if (item is null)
                throw new KeyNotFoundException("Cart item not found.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            if (quantity > item.Quantity)
                throw new InvalidOperationException("Insufficient quantity.");

            if (quantity == item.Quantity)
                Items.Remove(item);
            else
                item.DecreaseQuantity(quantity);

            UpdatedAt = DateTime.UtcNow;
        }
        public void Clear()
        {
            Items.Clear();
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetCreatedAt(DateTime dateTime)
        {
            CreatedAt = dateTime;
        }
        public void SetUpdateAt(DateTime time)
        {
            UpdatedAt = time;
        }
    }
}

