using ECommerceBackend.Business.Abstract;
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
    public class JwtService(IConfiguration _config) : IJwtService
    {
        public string GenerateToken(string userid , string name)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];
            var expire = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:Expire"]));

            var claims = new List<Claim> {
                new Claim(JwtRegisteredClaimNames.Sub , userid),
                new Claim("name" , name)
            };

            var token = new JwtSecurityToken(issuer , audience , claims , expires : expire ,
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key) , SecurityAlgorithms.HmacSha256)
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
