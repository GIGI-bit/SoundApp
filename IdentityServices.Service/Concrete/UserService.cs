using IdentityServices.DataAccessLayer.Dal;
using IdentityServices.Models;
using IdentityServices.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IdentityServices.Service.Concrete
{
    public class UserService : IUserService
    {
        private IUserDal _userDal;

        public UserService(IUserDal userDal)
        {
            _userDal = userDal;
        }
        public async Task AddAsync(User user)
        {
            await _userDal.AddAsync(user);
        }

        public async Task DeleteAsync(string id)
        {
            var user = await _userDal.GetByIdAsync(id);
            await _userDal.DeleteAsync(user);
        }

     
        public async Task<List<User>> GetAllAsync(Expression<Func<User, bool>> predicate = null)
        {
            return await _userDal.GetAllAsync(predicate);
        }

        public async Task<User> GetAsync(Expression<Func<User, bool>> predicate = null)
        {
            return await _userDal.GetAsync(predicate);
        }

        public async Task<User> GetByIdAsync(string id)
        {
            return await _userDal.GetByIdAsync(id);
        }

        public async Task UpdateAsync(User user)
        {
            await _userDal.UpdateAsync(user);
        }
    }
}
