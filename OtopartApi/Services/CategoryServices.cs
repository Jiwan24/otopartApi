using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using OtopartApi.Data;
using OtopartApi.Dtos;
using OtopartApi.Models;

namespace OtopartApi.Services
{
    public class CategoryServices
    {
        private readonly AppDbContext _context;

        public CategoryServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAll()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetById(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task<Category> CreateCategory(CategoryCreateDto dto)
        {
            var category = new Category
            {
                Name = dto.Name
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<bool> UpdateCategory(int id, UpdateCategoryDto dto)
        {
            var update = await _context.Categories
                .FindAsync(id);
            if (update == null) return false;
            update.Name = dto.Name;
            await _context.SaveChangesAsync();
            return true;
        }   

        public async Task<bool> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return false;
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
