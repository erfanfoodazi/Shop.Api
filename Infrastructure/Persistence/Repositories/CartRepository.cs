using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces.Repositories;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{


    public class CartRepository : ICartRepository
    {
        private readonly ShopDbContext _context;
        public CartRepository(ShopDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Cart cart, CancellationToken cancellationToken)
        {
            var items = cart.Items;
            await _context.Carts.AddAsync(cart, cancellationToken);
            foreach (var item in items)
                await _context.CartItems.AddAsync(item, cancellationToken);
        }

        public async Task<Cart?> GetByIdAsync(int cartId, CancellationToken cancellationToken)
        {
            return await _context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cartId, cancellationToken);
        }

        public async Task<Cart?> GetByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            return await _context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        }

        public async Task UpdateAsync(Cart cart, CancellationToken cancellationToken)
        {
            var dbCart = await _context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cart.Id, cancellationToken);

            if (dbCart is null)
            {
                throw new KeyNotFoundException($"Cart with Id {cart.Id} not found");
            }

            var itemsToRemove = dbCart.Items
                .Where(i => !cart.Items.Any(ci => ci.ProductId == i.ProductId))
                .ToList();

            foreach (var item in itemsToRemove)
                _context.CartItems.Remove(item);

            foreach (var item in cart.Items)
            {
                var existing = dbCart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);
                if (existing is null)
                {
                    dbCart.Items.Add(item);
                }
                else if (existing.Quantity != item.Quantity)
                {
                    existing.SetQuantity(item.Quantity);
                }
            }
            await Task.CompletedTask;
        }

        public async Task ClearAsync(int cartId, CancellationToken cancellationToken)
        {
            var cart = await _context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cartId, cancellationToken);

            if (cart is null)
                throw new KeyNotFoundException($"Cart with Id {cartId} not found");

            _context.CartItems.RemoveRange(cart.Items);
            cart.Items.Clear();

            await Task.CompletedTask;
        }
    }
}