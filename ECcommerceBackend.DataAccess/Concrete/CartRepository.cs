using ECcommerceBackend.DataAccess.Context;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DataAccess.Repositories;
using ECommerceBackend.DTO.DTOs.Product;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.DataAccess.Concrete
{
    public class CartRepository : GenericRepository<Cart> , ICartRepository
    {
        public CartRepository(ECommerceContext context) : base(context)
        {
        }

        public async Task AddCart(int userId, List<CartItem> request)
        {
            var isUserExist = await _context.Users.AnyAsync(x => x.ID == userId);

            if (!isUserExist)
                throw new Exception("User not found");

            var cart = await table
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CartItems = new List<CartItem>()
                };

                await table.AddAsync(cart);
            }
            else
            {
                cart.UpdatedAt = DateTime.UtcNow;
            }

            foreach (var item in request)
            {
                var existingItem = cart.CartItems
                    .FirstOrDefault(x => x.ProductId == item.ProductId);

                if (existingItem != null)
                {
                    existingItem.Quantity += item.Quantity;
                }
                else
                {
                    cart.CartItems.Add(new CartItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                    });
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
