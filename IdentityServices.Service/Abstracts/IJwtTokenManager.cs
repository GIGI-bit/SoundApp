using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityServices.Service.Abstracts
{
    public interface IJwtTokenManager
    {
        string GenerateToken(string username,string userId);
    }
}
