using Microsoft.EntityFrameworkCore;
using OtopartApi.Data;
using OtopartApi.Dtos;
using OtopartApi.Models;

namespace OtopartApi.Services
{
    public class CartServices
    {
        private readonly AppDbContext _context;
        public CartServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CartDto> GetCart(int cartId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cart == null)
            {
                cart = new Cart();
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return new CartDto
            {
                CartId = cart.Id,
                Items = cart.Items.Select(i => new CartItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product!.Name,
                    Price = i.Product.Price,
                    Quantity = i.Quantity,
                    SubTotal = i.Product.Price * i.Quantity
                }).ToList(),
                Total = cart.Items.Sum(i => i.Product!.Price * i.Quantity)
            };
        }

        public async Task AddToCart(int cartId, AddCartDto dto)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cart == null)
            {
                cart = new Cart();
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var existingItem = cart.Items
                .FirstOrDefault(i => i.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> RemoveItem(int cartId, int productId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cart == null) return false;

            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item == null) return false;

            cart.Items.Remove(item);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task ClearCart(int cartId)
        {
            var items = _context.CartItems.Where(i => i.CartId == cartId);

            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }
}
