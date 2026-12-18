using System;

namespace Domain.Models
{
    public class CartItem
    {
        public int Id { get; private set; }

        public int CartId { get; private set; }

        public int ProductId { get; private set; }

        public int Quantity { get; private set; }

        private CartItem() { }

        public CartItem(
            int cartId,
            int productId,
            int quantity)
        {
            if (cartId <= 0)
                throw new ArgumentException("Invalid cart ID.");

            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            CartId = cartId;
            ProductId = productId;
            Quantity = quantity;
        }

        public void IncreaseQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            checked
            {
                Quantity += quantity;
            }
        }

        public void DecreaseQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            if (Quantity < quantity)
                throw new InvalidOperationException("Insufficient quantity.");

            Quantity -= quantity;
        }

        public void SetQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            Quantity = quantity;
        }
    }
}
