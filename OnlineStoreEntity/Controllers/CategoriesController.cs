using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStoreEntity.Models;
using OnlineStoreEntity.DTO;
using OnlineStoreEntity.DTO.CategoryDTO;

namespace OnlineStoreEntity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CategoriesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet] 

        public async Task<ActionResult<List<CategoryDto>>> GetCategories()
        {
            var categories = await _db.Categories
                            .Select(c => new CategoryDto
                            {
                                Id = c.Id,
                                Name = c.Name,
                            })
                            .ToListAsync();
            return Ok(categories);
        }

        [HttpPost]

        public async Task<ActionResult<CategoryDto>> AddCategory(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
            };

            _db.Categories.Add(category);
            await _db.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return Ok(result);

        }


        [HttpGet("{id}")]

        public async Task<ActionResult<CategoryDto>> GetCategoriesById(int id)
        {
            var category = await _db.Categories
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .FirstOrDefaultAsync();

            if (category == null)
            {
                return NotFound($"Category with id {id} was not found");
            }

            return Ok(category);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoryById(int id)
        {           
            var category = await _db.Categories.FirstOrDefaultAsync(c =>  c.Id == id);
            if(category == null)
            {
                return NotFound($"Category with id {id} was not found");
            }
            bool hasProduct = await _db.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProduct)
            {
                return Conflict("Category has products and cannot be deleted");
            }

            _db.Categories.Remove(category);
               await _db.SaveChangesAsync();
                return NoContent();          
        } 
    }
}
