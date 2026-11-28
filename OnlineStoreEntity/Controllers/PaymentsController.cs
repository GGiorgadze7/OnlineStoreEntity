using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStoreEntity.DTO.OrdersDTO;
using OnlineStoreEntity.DTO.PaymentDTO;
using OnlineStoreEntity.Models;

namespace OnlineStoreEntity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PaymentsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<PaymentDto>>> GetPayments()
        {
            var payments = await _db.Payments
                            .Select(p => new PaymentDto
                            {
                                Id = p.Id,
                                OrderId = p.OrderId,
                                Amount = p.Amount,
                                PaymentDate = p.PaymentDate,
                                PaymentMethod = p.PaymentMethod
                            }).ToListAsync();

            return Ok(payments);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDto>> GetPaymentsById(int id)
        {
            var payments = await _db.Payments
                            .Where(p => p.Id == id)
                            .Select(p => new PaymentDto
                            {
                                Id = p.Id,
                                OrderId = p.OrderId,
                                Amount = p.Amount,
                                PaymentDate = p.PaymentDate,
                                PaymentMethod = p.PaymentMethod

                            }).FirstOrDefaultAsync();

            if(payments == null)
            {
                return NotFound($"Payment with id {id} was not found");
            }

            return Ok(payments);

        }

        [HttpPost]
        public async Task<ActionResult<PaymentDto>> AddPayment(CreatePaymentDto dto)
        {
                if(dto.Amount <= 0)
            {
                return BadRequest("Amount must be greater than 0");
            }


            var order = await _db.Orders.FindAsync(dto.OrderId);
            if (order == null)
            {
                return NotFound($"Order with id {dto.OrderId} was not found");
            }

            var total = await _db.OrderItems
        .Where(oi => oi.OrderId == dto.OrderId)
        .SumAsync(oi => oi.Quantity * oi.UnitPrice);

            var alreadyPaid = await _db.Payments
                .Where(p => p.OrderId == dto.OrderId)
                .SumAsync(p => p.Amount);

            if (alreadyPaid + dto.Amount > total)
            {
                return BadRequest($"Payment exceeds order total. Remaining: {total - alreadyPaid}");
            }

            var payment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                PaymentDate = DateTime.Now
            };

            _db.Payments.Add(payment);

            var result = new PaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod
            };

            return CreatedAtAction(nameof(GetPaymentsById), new { id = payment.Id }, result);

        }



    }
}
