using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Product
    {
        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public decimal Price { get; private set; }

        public int Quantity { get; private set; }

        public int CategoryId { get; private set; }

        public Category Category { get; private set; } = null!;

        public bool IsActive { get; private set; }
        public int SellerId { get; private set; }
        public Seller? Seller {get; private set; }  

        public bool IsAvailableForSale =>
            IsActive && Quantity > 0;

        private Product() { }

        public Product(
            string name,
            decimal price,
            int quantity,
            int categoryId,
            int sellerId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");

            if (price <= 0)
                throw new ArgumentException("Price must be positive.");

            if (quantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            if (categoryId <= 0)
                throw new ArgumentException("Invalid category ID.");

            if (sellerId <= 0)
                throw new ArgumentException("Invalid seller ID.");

            Name = name.Trim();
            Price = price;
            Quantity = quantity;
            CategoryId = categoryId;
            IsActive = true;
            SellerId = sellerId;
        }

        public void ChangePrice(decimal price)
        {
            if (price <= 0)
                throw new ArgumentException("Price must be positive.");

            Price = price;
        }

        public void IncreaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");
            checked
            {
                Quantity += quantity;
            }
            // Quantity += quantity;
        }

        public void DecreaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            if (Quantity < quantity)
                throw new InvalidOperationException("Insufficient stock.");

            Quantity -= quantity;
        }

        public void ChangeName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Product name cannot be empty.");

            if (newName.Trim() == Name.Trim())
                throw new ArgumentException("New name must be different from the current name.");

            Name = newName.Trim();
        }


        public void ChangeCategory(int newCategoryId)
        {
            if (newCategoryId <= 0)
                throw new ArgumentException("Invalid category ID.");

            if (newCategoryId == CategoryId)
                throw new ArgumentException("New category ID must be different from the current category ID.");

            CategoryId = newCategoryId;
        }

        public void Sell(int quantity)
        {
            if (!IsActive)
                throw new InvalidOperationException("Product is inactive.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            if (Quantity < quantity)
                throw new InvalidOperationException("Insufficient stock.");

            DecreaseStock(quantity);
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Activate()
        {
            IsActive = true;
        }
    }
}