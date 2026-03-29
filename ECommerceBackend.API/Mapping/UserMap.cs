using AutoMapper;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DTO.DTOs.User;

namespace ECommerceBackend.API.Mapping
{
    public class UserMap : Profile
    {
        public UserMap()
        {
            CreateMap<User, AddUser>().ReverseMap();
            CreateMap<User, UpdateUser>().ReverseMap();
        }
    }
}
