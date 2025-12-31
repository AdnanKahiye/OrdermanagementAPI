namespace OrderManagement.Mapping
{
    // Mapping/AppProfile.cs
    using AutoMapper;
    using OrderManagement.Dtos;
    using OrderManagement.modles;
    using static System.Runtime.InteropServices.JavaScript.JSType;

    public class AppProfile : Profile
    {
        public AppProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>();

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductName, m => m.MapFrom(s => s.Product.Name));
            CreateMap<Order, OrderDto>()
                .ForMember(d => d.Status, m => m.MapFrom(s => s.Status.ToString()));
        }
    }

}
