using ECcommerceBackend.Entites.Models;
using ECommerceBackend.Business.Abstract;
using ECommerceBackend.DataAccess.Concrete;
using ECommerceBackend.DataAccess.Repositories;
using ECommerceBackend.DTO.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Concrete
{
    public class ProductService : GenericService<Product> , IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IGenericRepository<Product> _data , IProductRepository productRepository) : base(_data)
        {
            _productRepository = productRepository;
        }

        public async Task<Product> AddProduct(Product entity)
        {
            var product = await _productRepository.Create(entity);
            return product;
        }

        public async Task<List<SelectProduct>> SGetProductsWithCategory()
        {
            return await _productRepository.GetProductsWithCategory();
        }
    }
}
