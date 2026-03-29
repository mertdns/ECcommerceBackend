using AutoMapper;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.Business.Abstract;
using ECommerceBackend.DTO.DTOs.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(IGenericService<Category> _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<DTOCategory>>> GetAll()
        {
            var Categories = await _service.SGetAll();

            var data = _mapper.Map<List<DTOCategory>>(Categories);

            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetById([FromRoute] int id)
        {
            var data = await _service.SGetById(id);

            var category = _mapper.Map<DTOCategory>(data);

            return Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult<Category>> Post([FromBody] DTOCategory request)
        {
            var entity = _mapper.Map<Category>(request);
            entity.CreatedAt = DateTime.Now;
            entity.UpdatedAt = DateTime.Now;
            await _service.SCreate(entity);
            return Ok(entity);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Category>> Put([FromBody] DTOCategory request, [FromRoute] int id)
        {
            var entity = _mapper.Map<Category>(request);
            entity.UpdatedAt = DateTime.Now;
            entity.ID = id;
            await _service.SUpdate(entity);
            return Ok(entity);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            await _service.SDeleteById(id);
            return Ok("Silme işlemi başarılı");
        }
    }
}
