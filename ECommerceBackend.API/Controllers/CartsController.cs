using AutoMapper;
using ECcommerceBackend.Entites.Models;
using ECommerceBackend.Business.Abstract;
using ECommerceBackend.DTO.DTOs.Cart;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController(ICartService _service , IMapper _mapper) : ControllerBase
    {
        [HttpPost("{userid}")]
        public async Task<ActionResult> PostCart([FromBody] List<AddCartItem> request, [FromRoute] int userid)
        {
            var cartItems = _mapper.Map<List<CartItem>>(request);

            if (request == null || !request.Any())
                return BadRequest("Cart items cannot be empty");

            await _service.SAddCart(userid , cartItems);
            return Ok("Cart Posted");
        }
    }
}
