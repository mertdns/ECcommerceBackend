using AutoMapper;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DTO.DTOs.Product;

namespace ECommerceBackend.API.Mapping
{
    public class ProductMap : Profile
    {
        public ProductMap()
        {
            CreateMap<Product, AddProduct>().ReverseMap();
            CreateMap<Product, UpdateProduct>().ReverseMap();
            CreateMap<Product, SelectProduct>().ReverseMap();
        }
    }
}
