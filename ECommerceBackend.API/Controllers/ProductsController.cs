using AutoMapper;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.Business.Abstract;
using ECommerceBackend.Business.Concrete;
using ECommerceBackend.DataAccess.Concrete;
using ECommerceBackend.DataAccess.Repositories;
using ECommerceBackend.DTO.DTOs.Product;
using ECommerceBackend.DTO.DTOs.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService _service, IMapper _mapper, ProductRepository _productRepository) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<SelectProduct>>> GetAll()
        {
            var products = await _productRepository.GetProductsWithCategory();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById([FromRoute] int id)
        {
            var data = await _service.SGetById(id);
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<SelectProduct>> Post([FromBody] AddProduct request)
        {
            var entity = _mapper.Map<Product>(request);
            entity.CreatedAt = DateTime.Now;
            entity.UpdatedAt = DateTime.Now;

            var product = await _service.SCreate(entity);
            var response = _mapper.Map<Product>(product);
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SelectProduct>> Put([FromBody] UpdateProduct request, [FromRoute] int id)
        {
            var entity = _mapper.Map<Product>(request);
            entity.UpdatedAt = DateTime.Now;
            entity.ID = id;
            var product = await _service.SUpdate(entity);
            var response = _mapper.Map<Product>(product);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            await _service.SDeleteById(id);
            return Ok("Silme işlemi başarılı");
        }
    }
}
