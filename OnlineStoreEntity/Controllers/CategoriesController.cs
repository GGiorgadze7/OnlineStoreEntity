using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStoreEntity.Models;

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

        [HttpGet("Categories")] 

        public async Task<ActionResult<List<Category>>> GetCategories()
        {
            var categories = await _db.Categories.ToListAsync();
            return Ok(categories);
        }

        [HttpPost("Categories")]

        public async Task<IActionResult> AddCategory(Category category)
        {
            _db.Categories.Add(category);
           await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCategoriesById), new { id = category.Id }, category);
        }


        [HttpGet("CategoryById")]

        public  IActionResult GetCategoriesById(int id)
        {
            var category = _db.Categories.FirstOrDefault(c => c.Id == id);
            if(category == null)
            {
                return NotFound($"Category with id {id} was not found");
            }
                return Ok(category);

        }
       
    }
}
