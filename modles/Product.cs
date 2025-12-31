namespace OrderManagement.modles
{
    // Domain/Product.cs
    public class Product
    {
        public int Id { get; set; }
        public string SKU { get; set; } = default!;
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }

    // Domain/Customer.cs
    public class Customer
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!; // links Identity user
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public List<Order> Orders { get; set; } = new();
    }

    public enum OrderStatus { Pending, Paid, Shipped, Completed, Cancelled }

    // Domain/Order.cs
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public List<OrderItem> Items { get; set; } = new();
        public Payment? Payment { get; set; }
    }

    // Domain/OrderItem.cs
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // Domain/Payment.cs
    public class Payment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public string ProviderReference { get; set; } = default!;
        public DateTime PaidAt { get; set; }
        public decimal Amount { get; set; }
    }

}
