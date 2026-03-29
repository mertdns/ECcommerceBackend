using AutoMapper;
using ECommerceBackend.DTO.DTOs.Seller;
using ECommerceBackend.Entites.Models;

namespace ECommerceBackend.API.Mapping
{
    public class SellerMap : Profile
    {
        public SellerMap()
        {
            CreateMap<Seller, AddSeller>().ReverseMap();
            CreateMap<Seller, UpdateSeller>().ReverseMap();
            CreateMap<Seller, SelectSeller>().ReverseMap();
        }
    }
}
