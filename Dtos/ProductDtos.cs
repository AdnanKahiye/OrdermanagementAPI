namespace OrderManagement.Dtos
{
    // Dtos/ProductDtos.cs
    public record ProductDto(int Id, string SKU, string Name, decimal Price, int Stock);
    public record CreateProductDto(string SKU, string Name, decimal Price, int Stock);
    public record UpdateProductDto(string Name, decimal Price, int Stock);

    // Dtos/OrderDtos.cs
    public record AddItemDto(int ProductId, int Quantity);
    public record CreateOrderDto(List<AddItemDto> Items);
    public record OrderItemDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice);
    public record OrderDto(int Id, DateTime CreatedAt, string Status, decimal Subtotal, decimal Discount, decimal Total, List<OrderItemDto> Items);

}
