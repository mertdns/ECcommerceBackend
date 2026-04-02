using ECcommerceBackend.Entites.Models;
using ECommerceBackend.Business.Abstract;
using ECommerceBackend.DataAccess.Concrete;
using ECommerceBackend.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Concrete
{
    public class UserService  : GenericService<User> , IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IGenericRepository<User> _data , IUserRepository userRepository) : base(_data)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> SUserExistsAsync(string userIdOrEmail)
        {
            return await _userRepository.UserExistsAsync(userIdOrEmail);
        }

        public async Task<User> SValidateUserAsync(string email, string password)
        {
            return await _userRepository.ValidateUserAsync(email, password);
        }
    }
}
