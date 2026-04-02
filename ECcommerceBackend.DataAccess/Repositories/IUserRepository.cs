using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DTO.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.DataAccess.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<bool> UserExistsAsync(string userIdOrEmail);
        Task<User> ValidateUserAsync(string email, string password);
    }
}
