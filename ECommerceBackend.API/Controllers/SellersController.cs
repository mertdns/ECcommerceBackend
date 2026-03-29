using AutoMapper;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.Business.Abstract;
using ECommerceBackend.DTO.DTOs.Seller;
using ECommerceBackend.DTO.DTOs.User;
using ECommerceBackend.Entites.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellersController(IGenericService<Seller> _service , IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<SelectSeller>>> GetAll()
        {
            var sellers = await _service.SGetAll();

            var response = _mapper.Map<List<SelectSeller>>(sellers);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SelectSeller>> GetById([FromRoute] int id)
        {
            var data = await _service.SGetById(id);

            var response = _mapper.Map<SelectSeller>(data);

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<SelectSeller>> Post([FromBody] AddSeller request)
        {
            var entity = _mapper.Map<Seller>(request);
            entity.CreatedAt = DateTime.Now;
            entity.UpdatedAt = DateTime.Now;
            var seller = await _service.SCreate(entity);
            var response = _mapper.Map<SelectSeller>(seller);
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SelectSeller>> Put([FromBody] UpdateSeller request, [FromRoute] int id)
        {
            var entity = _mapper.Map<Seller>(request);
            entity.UpdatedAt = DateTime.Now;
            entity.ID = id;
            var seller = await _service.SUpdate(entity);
            var response = _mapper.Map<SelectSeller>(seller);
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
