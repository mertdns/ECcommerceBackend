using ECcommerceBackend.DataAccess.Context;
using ECommerceBackend.Business.Abstract;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Concrete
{
    public class JwtService(IConfiguration _config , ECommerceContext _context) : IJwtService
    {
        public async Task<string> GenerateToken(int userid)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];
            var expire = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:Expire"]));

            var adminClaim = new Claim(ClaimTypes.Role, "admin");
            var userClaim = new Claim(ClaimTypes.Role, "user");

            var user = await _context.Users.Where(x => x.ID == userid)
                .Select(x => new
                {
                    x.Name,
                    x.Role
                })
                .SingleAsync();
            
            var claims = new List<Claim> {
                new Claim(JwtRegisteredClaimNames.Sub , userid.ToString()),
                new Claim("name" , user.Name),
            };

            claims.Add(user.Role == "admin" ? adminClaim : userClaim);

            var token = new JwtSecurityToken(issuer , audience , claims , expires : expire ,
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key) , SecurityAlgorithms.HmacSha256)
               );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
