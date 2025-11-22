using IdentityServices.Core.DataAccess;
using IdentityServices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityServices.DataAccessLayer.Dal
{
    public class UserDal : EntityRepository<Identity_DB, User>, IUserDal
    {
        private readonly Identity_DB _db;
        public UserDal(Identity_DB context, Identity_DB db) : base(context)
        {
            _db = db;
        }
    }
}
