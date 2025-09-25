using AutoMapper;
using BookingApp.Models;
using BookingApp.DTOs.UserDtos;
using BookingApp.DTOs.ProductDto;
using BookingApp.DTOs.CartItemDto;

namespace BookingApp.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ======================
            // USER
            // ======================
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserRegisterDto, User>();
            CreateMap<UserLoginDto, User>();

            // ======================
            // PRODUCT
            // ======================
            CreateMap<Product, ProductDto>().ReverseMap();

            // ======================
            // CART ITEM
            // ======================
            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.ProductName,
                           opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.Price,
                           opt => opt.MapFrom(src => src.Product.Price))
                .ReverseMap();
        }
    }
}
