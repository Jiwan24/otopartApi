using Microsoft.EntityFrameworkCore;
using OtopartApi.Data;
using OtopartApi.Dtos;
using OtopartApi.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OtopartApi.Services
{
    public class ProductServices
    {
        private readonly AppDbContext _context;
        public ProductServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ReadProductDto>> GetAll()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Select(p => new ReadProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : "",
                    ImageUrl = p.ImageUrl
                })
                .ToListAsync();
        }

        public async Task<ReadProductDto?> GetProductByIdAsync(int id)
        {
            return await _context.Products
           .Include(p => p.Category)
           .Where(p => p.Id == id)
           .Select(p => new ReadProductDto
           {
               Name = p.Name,
               Description = p.Description,
               Price = p.Price,
               Stock = p.Stock,
               CategoryId = p.CategoryId,
               CategoryName = p.Category != null ? p.Category.Name : "",
               ImageUrl = p.ImageUrl
           })
           .FirstOrDefaultAsync();
        }

        public async Task<Product> CreateProduct(CreateProductDto dto)
        {
            string imagePath = "";

            if (dto.Image != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                imagePath = "/images/" + fileName;
            }
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                ImageUrl = imagePath,
                CategoryId = dto.CategoryId

            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<bool> UpdateProduct(int id, UpdateProductDto updated)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.Name = updated.Name;
            product.Description = updated.Description;
            product.Price = updated.Price;
            product.Stock = updated.Stock;
            product.CategoryId = updated.CategoryId;
            product.ImageUrl = updated.ImageUrl;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
