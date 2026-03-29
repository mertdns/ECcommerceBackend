using ECommerceBackend.Business.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(JwtService _jwtService , UserService _userService) : ControllerBase
    {
        [HttpPost]
        [AllowAnonymous] //doğrulama gerekmez
        public async Task<ActionResult> Login(LoginRequest request)
        {
            var isExists =  await _userService.SUserExistsAsync(request.Email);

            if (isExists)
            {
                var user = await _userService.SValidateUserAsync(request.Email , request.Password);
                var token = _jwtService.GenerateToken(user.ID.ToString() , user.Name);
                return Ok(new { token });
            }

            return NotFound("user is not found");
        }
    }
}
