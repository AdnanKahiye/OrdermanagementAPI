using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OrderManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  // Controllers/OrdersController.cs
using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using OrderManagement.Dtos;
    using OrderManagement.Iinterface;
    using OrderManagement.modles;

    [ApiController]
    [Route("api/orders")]
    [Authorize(Roles = "Customer")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IOrderService _orders;
        private readonly IOwnershipService _own;
        private readonly IMapper _mapper;

        public OrdersController(AppDbContext db, IOrderService orders, IOwnershipService own, IMapper mapper)
        { _db = db; _orders = orders; _own = own; _mapper = mapper; }

        [HttpGet]
        public async Task<IEnumerable<OrderDto>> GetMyOrders()
        {
            var userId = _own.GetUserId(User)!;
            var orders = await _db.Orders.AsNoTracking()
                .Where(o => o.Customer.UserId == userId)
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<OrderDto>>(orders);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create(CreateOrderDto dto)
        {
            var customer = await _db.Customers.FirstAsync(c => c.UserId == _own.GetUserId(User)!);
            var order = await _orders.CreateOrderAsync(customer.Id, dto.Items, HttpContext.RequestAborted);
            await _db.Entry(order).Collection(o => o.Items).LoadAsync();
            await _db.Entry(order).Reference(o => o.Customer).LoadAsync();
            var mapped = _mapper.Map<OrderDto>(order);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, mapped);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            if (!await _own.OwnsOrderAsync(User, id)) return Forbid();
            var order = await _db.Orders.AsNoTracking()
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order is null) return NotFound();
            return _mapper.Map<OrderDto>(order);
        }

        [HttpPost("{id:int}/confirm-payment")]
        public async Task<ActionResult<OrderDto>> ConfirmPayment(int id, decimal amount, string providerRef)
        {
            if (!await _own.OwnsOrderAsync(User, id)) return Forbid();
            var order = await _orders.ConfirmPaymentAsync(id, amount, providerRef, HttpContext.RequestAborted);
            await _db.Entry(order).Collection(o => o.Items).LoadAsync();
            return _mapper.Map<OrderDto>(order);
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            if (!await _own.OwnsOrderAsync(User, id)) return Forbid();
            var order = await _db.Orders.FindAsync(id);
            if (order is null) return NotFound();
            if (order.Status is not OrderStatus.Pending) return BadRequest("Cannot cancel.");
            order.Status = OrderStatus.Cancelled;

            // release stock
            var items = await _db.OrderItems.Where(i => i.OrderId == id).Include(i => i.Product).ToListAsync();
            foreach (var i in items) i.Product.Stock += i.Quantity;

            await _db.SaveChangesAsync();
            return NoContent();
        }
    }

}
