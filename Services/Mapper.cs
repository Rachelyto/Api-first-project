using AutoMapper;
using DTO;
using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class Mapper:Profile
    {
        public Mapper()
        {
            //CreateMap<Order, OrderDTOResponse>().ReverseMap();
            //CreateMap<Order, OrderDTORequest>().ReverseMap();
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName)).ReverseMap();
            CreateMap<User, UserDTOResponse>().ReverseMap();
            CreateMap<UserDTORequest, User>().ReverseMap();
            CreateMap<OrderIteam, OrderItemDTORequest>().ReverseMap();
            //CreateMap<OrderIteam, OrderItemDTOResponse>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName)).ReverseMap();
            CreateMap<Order, OrderDTOResponse>()
                .ForCtorParam("OrderItems", opt => opt.MapFrom(src => src.OrderIteams));

            CreateMap<OrderDTORequest, Order>()
                .ForMember(dest => dest.OrderIteams, opt => opt.MapFrom(src => src.OrderItems));

            CreateMap<OrderIteam, OrderItemDTOResponse>()
                .ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName));
        }
    }
}
