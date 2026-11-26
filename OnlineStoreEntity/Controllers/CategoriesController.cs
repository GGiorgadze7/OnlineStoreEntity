using Microsoft.AspNetCore.Mvc;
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
            return _db.Categories.ToList();
        }

        [HttpPost("Categories")]

        public async Task<IActionResult> AddCategory(Category category)
        {
            _db.Categories.Add(category);
           await _db.SaveChangesAsync();
            return Ok();
        }


        [HttpGet("CategoryById")]

        public async Task<IActionResult> GetCategoriesById(int id)
        {
            var category =  _db.Categories.FirstOrDefault(c => c.Id == id);
            if(category == null)
            {
                return NotFound($"Category with id {id} was not found");
            }
                return Ok(category);

        }
       
    }
}
