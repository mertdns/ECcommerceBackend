using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DTO.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Abstract
{
    public interface IProductService : IGenericService<Product>
    {
        Task<List<SelectProduct>> SGetProductsWithCategory();
        Task<Product> AddProduct(Product entity);
    }
}
