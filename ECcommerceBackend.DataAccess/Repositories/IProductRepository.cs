using ECommerceBackend.DTO.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.DataAccess.Repositories
{
    public interface IProductRepository
    {
        Task<List<SelectProduct>> GetProductsWithCategory();
    }
}
