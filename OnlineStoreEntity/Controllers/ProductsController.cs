using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStoreEntity.DTO.CategoryDTO;
using OnlineStoreEntity.DTO.ProductDTO;
using OnlineStoreEntity.Models;

namespace OnlineStoreEntity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]

        public async Task<ActionResult<List<ProductDto>>> GetProducts()
        {
            var products = await _db.Products
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    IsActive = p.IsActive,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();

            return Ok(products);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await _db.Products
                            .Where(p => p.Id == id)
                            .Select(p => new ProductDto
                            {
                                Id = p.Id,
                                Name = p.Name,
                                Price = p.Price,
                                StockQuantity = p.StockQuantity,
                                IsActive = p.IsActive,
                                CategoryId = p.CategoryId,
                                CategoryName = p.Category.Name
                            })
                            .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound($"Product with id {id} was not found");
            }

            return Ok(product);

        }

        [HttpPost]
        public async Task<ActionResult<ProductDto>> AddProduct(CreateProductDto dto)
        {
            var category = await _db.Categories.FindAsync(dto.CategoryId);
            if (category == null)
            {
                return BadRequest("Category does not exist");
            }
            var products = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                IsActive = dto.IsActive,
                CategoryId = dto.CategoryId
             
            };

            _db.Products.Add(products);
            await _db.SaveChangesAsync();

            var result = new ProductDto
            {
                Id = products.Id,
                CategoryId = products.CategoryId,
                Name = products.Name,
                Price = products.Price,
                StockQuantity = products.StockQuantity,
                CategoryName = products.Category.Name,
                IsActive = products.IsActive
            };


            return CreatedAtAction(nameof(GetProductById), new { id = products.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDto>> UpdateProduct(int id, UpdateProductDto dto)
        {
            var category = await _db.Categories.FindAsync(dto.CategoryId);
            if (category == null)
            {
                return BadRequest("Category does not exist");
            }

            var products = await _db.Products.FindAsync(id);
            if (products == null)
            {
                return  BadRequest($"Product id {id} not found.");
            }
            
            products.Name = dto.Name;
            products.Price = dto.Price;
            products.StockQuantity = dto.StockQuantity;
            products.IsActive = dto.IsActive;
            products.CategoryId = dto.CategoryId;
          
            await _db.SaveChangesAsync();

            var result = new ProductDto
            {
                Id = products.Id,
                CategoryId = products.CategoryId,
                Name = products.Name,
                Price = products.Price,
                StockQuantity = products.StockQuantity,
                CategoryName = products.Category.Name,
                IsActive = products.IsActive
            };

            return Ok(result);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductById(int id)
        {
            bool inOrder = await _db.OrderItems.AnyAsync(oi => oi.ProductId == id);
            if(inOrder)
            {
                return Conflict("Product is part of existing orders and cannot be deleted");
            }

            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound($"Product with id {id} was not found");
            }
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            return NoContent();

        }


    }
}
