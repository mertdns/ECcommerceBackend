using ECcommerceBackend.Entites.Models;
using ECommerceBackend.Business.Abstract;
using ECommerceBackend.DataAccess.Concrete;
using ECommerceBackend.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Concrete
{
    public class CartService : GenericService<Cart> , ICartService
    {
       private readonly ICartRepository _cartRepository;
        public CartService(IGenericRepository<Cart> _data , ICartRepository cartRepository) : base(_data)
        {
            _cartRepository = cartRepository;
        }

        public async Task SAddCart(int userid, List<CartItem> request)
        {
            await _cartRepository.AddCart(userid , request);
        }
    }
}
