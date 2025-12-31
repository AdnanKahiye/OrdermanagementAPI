using OrderManagement.Dtos;
using OrderManagement.modles;

namespace OrderManagement.Iinterface
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(int customerId, IEnumerable<AddItemDto> items, CancellationToken ct);
        Task<Order> ConfirmPaymentAsync(int orderId, decimal amount, string providerRef, CancellationToken ct);
    }

    public class OrderService : IOrderService
    {
        private readonly AppDbContext _db;
        public OrderService(AppDbContext db) => _db = db;

        public async Task<Order> CreateOrderAsync(int customerId, IEnumerable<AddItemDto> items, CancellationToken ct)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            var productIds = items.Select(i => i.ProductId).ToList();
            var products = await _db.Products.Where(p => productIds.Contains(p.Id)).ToListAsync(ct);

            var order = new Order { CustomerId = customerId, Status = OrderStatus.Pending };
            foreach (var item in items)
            {
                var product = products.First(p => p.Id == item.ProductId);
                if (product.Stock < item.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for {product.SKU}");

                product.Stock -= item.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }

            order.Subtotal = order.Items.Sum(i => i.UnitPrice * i.Quantity);
            order.Discount = 0m;
            order.Total = order.Subtotal;

            _db.Orders.Add(order);
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return order;
        }

        public async Task<Order> ConfirmPaymentAsync(int orderId, decimal amount, string providerRef, CancellationToken ct)
        {
            var order = await _db.Orders.Include(o => o.Items).FirstAsync(o => o.Id == orderId, ct);
            if (order.Status != OrderStatus.Pending) throw new InvalidOperationException("Order not payable.");
            if (amount != order.Total) throw new InvalidOperationException("Amount mismatch.");

            order.Status = OrderStatus.Paid;
            order.Payment = new Payment { OrderId = order.Id, Amount = amount, ProviderReference = providerRef, PaidAt = DateTime.UtcNow };
            await _db.SaveChangesAsync(ct);
            return order;
        }
    }

}
