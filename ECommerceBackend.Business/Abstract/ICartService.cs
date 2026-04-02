using ECcommerceBackend.Entites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Abstract
{
    public interface ICartService : IGenericService<Cart>
    {
        Task SAddCart(int userid, List<CartItem> request);
    }
}
