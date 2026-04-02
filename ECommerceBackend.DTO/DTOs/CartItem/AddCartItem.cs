using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.DTO.DTOs.Cart
{
    public class AddCartItem
    {
        public int ProductId { get; set; }
        public int CartId { get; set; }
    }
}
