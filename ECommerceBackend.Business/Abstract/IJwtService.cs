using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Abstract
{
    public interface IJwtService
    {
        Task<string> GenerateToken(int userid);
    }
}
