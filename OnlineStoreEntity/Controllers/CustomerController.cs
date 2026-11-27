using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStoreEntity.DTO.CustomerDTO;
using OnlineStoreEntity.Models;

namespace OnlineStoreEntity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CustomerController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<CustomerDto>> GetCustomers()
        {
            var customers = await _db.Customers
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Phone = c.Phone,
                    CreateDate = c.CreateDate
                }).ToListAsync();

            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetCustomerById(int id)
        {
            var customer = await _db.Customers
                .Where(c => c.Id == id)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Phone = c.Phone,
                    CreateDate = c.CreateDate
                }).FirstOrDefaultAsync();
           
            if(customer == null)
            {
                return BadRequest($"Customer with id {id} was not found");
            } 

            return Ok(customer);

        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> AddCustomer(CreateCustomerDto dto)
        {
            bool uniqueEmail = await _db.Customers.AnyAsync(c  => c.Email == dto.Email);
            if(uniqueEmail)
            {
                return Conflict("This Email already Exists, Please Try Another");
            }

            var customer = new Customer
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
            };

            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();

            var result = new CustomerDto
            {
                
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                CreateDate = customer.CreateDate,
                Email = dto.Email,
                Phone = dto.Phone,
                Id = customer.Id
            };

            return CreatedAtAction(nameof(GetCustomerById), new { id = customer.Id }, result);


        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerDto>> UpdateCustomerInfo(int id,  CustomerDto dto)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if(customer == null)
            {
                return NotFound($"Customer with id {id} was not found");
            }

            customer.FirstName = dto.FirstName;
            customer.LastName = dto.LastName;
            customer.CreateDate = dto.CreateDate;
            customer.Email = dto.Email;
            customer.Phone = dto.Phone;

            await _db.SaveChangesAsync();

            var result = new CustomerDto
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                CreateDate = dto.CreateDate,
                Email = dto.Email,
                Phone = dto.Phone,
            };


            return Ok(result);

        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomerById(int id)
        {
            bool hasOrders = await _db.Orders.AnyAsync(o => o.CustomerId == id);
            if (hasOrders)
            {
                return Conflict("You Cant Delete this Customer");
            }

            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null)
            {
                return BadRequest($"Customer with id {id} was not found");
            }

            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync();

            return NoContent();

        }


    }
}
