using ECcommerceBackend.DataAccess.Context;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DataAccess.Repositories;
using ECommerceBackend.DTO.DTOs.User;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.DataAccess.Concrete
{
    public class UserRepository : GenericRepository<User> , IUserRepository
    {
        public UserRepository(ECommerceContext context) : base(context)
        {
        }


        public async Task<bool> UserExistsAsync(string userIdOrEmail)
        {
            return await table
                .AnyAsync(u => u.ID.ToString() == userIdOrEmail || u.Email == userIdOrEmail);
        }

        public async Task<User?> ValidateUserAsync(string email, string password)
        {
            var user = await table
                .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == password);

            if (user == null)
                return null;


            return user;
        }
    }
}
