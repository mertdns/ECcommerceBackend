using AutoMapper;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.Business.Abstract;
using ECommerceBackend.Business.Concrete;
using ECommerceBackend.DTO.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService _service , IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAll()
        {
            var users =  await _service.SGetAll();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById([FromRoute] int id)
        {
            var data = await _service.SGetById(id);
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] AddUser request)
        {
            var entity = _mapper.Map<User>(request);
            entity.CreatedAt = DateTime.Now;
            entity.UpdatedAt = DateTime.Now;
            await _service.SCreate(entity);
            return Ok(entity);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<User>> Put([FromBody] UpdateUser request , [FromRoute] int id)
        {
            var entity = _mapper.Map<User>(request);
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
