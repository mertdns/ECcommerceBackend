using ECcommerceBackend.Entites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Abstract
{
    public interface IUserService : IGenericService<User>
    {
        Task<bool> SUserExistsAsync(string userIdOrEmail);
        Task<User> SValidateUserAsync(string email, string password);
    }
}
