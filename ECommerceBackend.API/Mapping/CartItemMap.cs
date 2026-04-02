using AutoMapper;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DTO.DTOs.Cart;

namespace ECommerceBackend.API.Mapping
{
    public class CartItemMap : Profile
    {
        public CartItemMap()
        {
            CreateMap<AddCartItem , CartItem>().ReverseMap();
        }
    }
}
