using ECcommerceBackend.DataAccess.Context;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.DataAccess.Repositories;
using ECommerceBackend.DTO.DTOs.Product;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.DataAccess.Concrete
{
    public class ProductRepository : GenericRepository<Product> , IProductRepository
    {
        public ProductRepository(ECommerceContext context) : base(context) 
        {
        }

        public override async Task<Product> Create(Product entity)
        {
            int id = entity.SellerId;

            if (_context.Sellers.Any(x => x.ID == id))
            {
                await table.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            else
            {
                await base.Create(entity);
            }

            return new Product();
        }

        public async Task<List<SelectProduct>> GetProductsWithCategory()
        {
            return await table
                .Select(p => new SelectProduct
                {
                    ID = p.ID,
                    Name = p.Name,
                    Price = p.Price,
                    Stock = p.Stock,
                    Description = p.Description,
                    CategoryName = p.Category.CategoryName
                })
                .ToListAsync();
        }
    }
}
