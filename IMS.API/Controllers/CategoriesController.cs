using IMS.API.DTOs;
using IMS.Data.Context;
using IMS.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public CategoriesController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
        {
            var categories = await _dbContext.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();

            return Ok(categories);
        }

        // POST: api/categories
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> CreateCategory(SaveCategoryDto dto)
        {
            string name = dto.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { message = "Category name is required." });
            }

            bool alreadyExists = await _dbContext.Categories
                .AnyAsync(c => c.IsActive && c.Name.ToLower() == name.ToLower());

            if (alreadyExists)
            {
                return Conflict(new { message = "This category already exists." });
            }

            var category = new Category { Name = name };

            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            return Ok(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            });
        }

        // PUT: api/categories/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<CategoryDto>> UpdateCategory(int id, SaveCategoryDto dto)
        {
            string name = dto.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { message = "Category name is required." });
            }

            var category = await _dbContext.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound(new { message = "Category not found." });
            }

            bool alreadyExists = await _dbContext.Categories
                .AnyAsync(c => c.Id != id && c.IsActive && c.Name.ToLower() == name.ToLower());

            if (alreadyExists)
            {
                return Conflict(new { message = "This category already exists." });
            }

            category.Name = name;
            await _dbContext.SaveChangesAsync();

            return Ok(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            });
        }

        // DELETE: api/categories/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _dbContext.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound(new { message = "Category not found." });
            }

            bool isInUse = await _dbContext.Products
                .AnyAsync(p => p.CategoryId == id && p.IsActive);

            if (isInUse)
            {
                return Conflict(new
                {
                    message = "This category cannot be deleted because it is assigned to a product."
                });
            }

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
