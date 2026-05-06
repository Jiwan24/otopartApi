using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtopartApi.Dtos;
using OtopartApi.Services;

namespace OtopartApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryServices _categoryServices;

        public CategoryController(CategoryServices categoryServices)
        {
            _categoryServices = categoryServices;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryServices.GetAll();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _categoryServices.GetById(id);
            if (category == null) return NotFound();
            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CategoryCreateDto dto)
        {
           var category = await _categoryServices.CreateCategory(dto);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpPut("{id}")]
        public async Task<bool> UpdateCategory(int id, UpdateCategoryDto dto)
        {
            var update = await _categoryServices
                .UpdateCategory(id, dto);
            return update;
        }
    }
}
