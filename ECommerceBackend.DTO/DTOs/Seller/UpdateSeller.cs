using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.DTO.DTOs.Seller
{
    public class UpdateSeller
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? UserName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int? Age { get; set; }
        public DateTime? BirthDate { get; set; }
        public string Phone { get; set; } = string.Empty;

        //token
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpire { get; set; }

    }
}
