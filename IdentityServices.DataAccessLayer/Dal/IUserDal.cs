using IdentityServices.Core.DataAccess;
using IdentityServices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityServices.DataAccessLayer.Dal
{
    public interface IUserDal : IEntityRepository<User>
    {
    }
}
