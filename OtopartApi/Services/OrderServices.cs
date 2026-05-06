using Microsoft.EntityFrameworkCore;
using OtopartApi.Data;
using OtopartApi.Dtos;
using OtopartApi.Models;

namespace OtopartApi.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 CHECKOUT
        public async Task<OrderDto?> Checkout(CheckoutDto dto)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.Id == dto.CartId);

            if (cart == null || !cart.Items.Any())
                return null;

            var order = new Order
            {
                CustomerName = dto.CustomerName,
                Address = dto.Address,
                OrderDate = DateTime.Now,
                Items = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var item in cart.Items)
            {
                var subtotal = item.Product!.Price * item.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                });

                total += subtotal;
            }

            order.TotalPrice = total;

            _context.Orders.Add(order);

            // 🔥 Clear cart setelah checkout
            _context.CartItems.RemoveRange(cart.Items);

            await _context.SaveChangesAsync();

            return new OrderDto
            {
                OrderId = order.Id,
                CustomerName = order.CustomerName,
                Total = order.TotalPrice,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductName = i.Product?.Name ?? "",
                    Quantity = i.Quantity,
                    Price = i.Price,
                    SubTotal = i.Price * i.Quantity
                }).ToList()
            };
        }

        // 🔹 GET ALL ORDERS
        public async Task<List<OrderDto>> GetAll()
        {
            return await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .Select(o => new OrderDto
                {
                    OrderId = o.Id,
                    CustomerName = o.CustomerName,
                    Total = o.TotalPrice,
                    Items = o.Items.Select(i => new OrderItemDto
                    {
                        ProductName = i.Product!.Name,
                        Quantity = i.Quantity,
                        Price = i.Price,
                        SubTotal = i.Price * i.Quantity
                    }).ToList()
                })
                .ToListAsync();
        }
    }
}
