using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStoreEntity.DTO.OrdersDTO;
using OnlineStoreEntity.Models;

namespace OnlineStoreEntity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public OrdersController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> GetOrders()
        {
            var orders = await _db.Orders.Select(o => new OrderDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Status = o.Status,
                ShippingAddress = o.ShippingAddress,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                Items = o.OrderItems.Select(oi => new OrderItemDto
                {
                    Quantity = oi.Quantity,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    UnitPrice = oi.UnitPrice
                }).ToList(),
                Payments = o.Payments.Select(p => new PaymentDto {
                    Amount = p.Amount,
                    Id = p.Id,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod,
                }).ToList(),
                TotalAmount = o.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice)
            }).ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrderById(int id)
        {
            var order = await _db.Orders
        .Where(o => o.Id == id)
        .Select(o => new OrderDto
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            Status = o.Status,
            ShippingAddress = o.ShippingAddress,
            CustomerId = o.CustomerId,
            CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
            Items = o.OrderItems.Select(oi => new OrderItemDto
            {
                Quantity = oi.Quantity,
                ProductId = oi.ProductId,
                ProductName = oi.Product.Name,
                UnitPrice = oi.UnitPrice
            }).ToList(),
            Payments = o.Payments.Select(p => new PaymentDto
            {
                Amount = p.Amount,
                Id = p.Id,
                PaymentDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
            }).ToList(),
            TotalAmount = o.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice)

        }).FirstOrDefaultAsync();
            if (order == null)
            {
                return NotFound($"Order with id {id} was not found");
            }

            return Ok(order);

        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> AddOrder(CreateOrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
            {
                return BadRequest("Order must contain at least one item");
            }

            if (dto.Items.Any(i => i.Quantity <= 0))
            {
                return BadRequest("Quantity must be greater than 0");
            }

            if (dto.Items.GroupBy(i => i.ProductId).Any(g => g.Count() > 1))
            {
                return BadRequest("Duplicate products in order");
            }

            bool customerExists = await _db.Customers.AnyAsync(c => c.Id == dto.CustomerId);
            if (!customerExists)
            {
                return BadRequest("Customer does not exist");
            }

            var productIds = dto.Items.Select(i => i.ProductId).ToList();
            var products = await _db.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                ShippingAddress = dto.ShippingAddress,
                OrderDate = DateTime.Now,
                Status = "Pending"
            };

            foreach (var item in dto.Items)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    return BadRequest($"Product with id {item.ProductId} does not exist");
                }

                if (!product.IsActive)
                {
                    return BadRequest();
                }

                if (product.StockQuantity < item.Quantity)
                {
                    return BadRequest();
                }

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                product.StockQuantity -= item.Quantity;
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            var result = await _db.Orders
          .Where(o => o.Id == order.Id)
          .Select(o => new OrderDto
         {
        Id = o.Id,
        OrderDate = o.OrderDate,
        Status = o.Status,
        ShippingAddress = o.ShippingAddress,
        CustomerId = o.CustomerId,
        CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
        Items = o.OrderItems.Select(oi => new OrderItemDto
         {
            Quantity = oi.Quantity,
            ProductId = oi.ProductId,
            ProductName = oi.Product.Name,
            UnitPrice = oi.UnitPrice
        }).ToList(),
        Payments = o.Payments.Select(p => new PaymentDto
        {
            Amount = p.Amount,
            Id = p.Id,
            PaymentDate = p.PaymentDate,
            PaymentMethod = p.PaymentMethod,
        }).ToList(),
        TotalAmount = o.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice)
        }).FirstAsync();

            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, result);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderById(int id)
        {
            var order = await _db.Orders
        .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
        .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound($"Order with id {id} was not found");
            }

            bool hasPayments = await _db.Payments.AnyAsync(p => p.OrderId  == id);
            if (hasPayments)
            {
                return Conflict("Order has payments and cannot be deleted");
            }

            foreach (var item in order.OrderItems)
            {
                item.Product.StockQuantity += item.Quantity;
            }

            _db.OrderItems.RemoveRange(order.OrderItems);
            _db.Orders.Remove(order);

            await _db.SaveChangesAsync();

            return NoContent();




        }






    } 


}
