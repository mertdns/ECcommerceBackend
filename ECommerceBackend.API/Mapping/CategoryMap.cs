using AutoMapper;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DTO.DTOs.Category;

namespace ECommerceBackend.API.Mapping
{
    public class CategoryMap : Profile
    {
        public CategoryMap()
        {
            CreateMap<Category, DTOCategory>().ReverseMap();
        }
    }
}
