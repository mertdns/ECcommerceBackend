using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECcommerceBackend.Entites.Models
{
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }       // Adet
        public decimal UnitPrice { get; set; }  // Sipariş anındaki fiyat (snapshot)
    }
}
