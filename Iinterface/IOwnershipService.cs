using OrderManagement.modles;
using System.Security.Claims;

namespace OrderManagement.Iinterface
{
    public interface IOwnershipService
    {
        Task<bool> OwnsOrderAsync(ClaimsPrincipal user, int orderId);
        string? GetUserId(ClaimsPrincipal user);
    }

    public class OwnershipService : IOwnershipService
    {
        private readonly AppDbContext _db;
        public OwnershipService(AppDbContext db) => _db = db;

        public string? GetUserId(ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.NameIdentifier);

        public async Task<bool> OwnsOrderAsync(ClaimsPrincipal user, int orderId)
        {
            var userId = GetUserId(user);
            if (userId is null) return false;
            var order = await _db.Orders.AsNoTracking()
                .Where(o => o.Id == orderId)
                .Select(o => new { o.Customer.UserId })
                .FirstOrDefaultAsync();
            return order is not null && order.UserId == userId;
        }
    }

}
