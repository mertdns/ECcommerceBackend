using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DTO.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.DataAccess.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<List<SelectProduct>> GetProductsWithCategory();
    }
}
