using IdentityServices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IdentityServices.Service.Abstracts
{
    public interface IUserService
    {
        Task<User> GetAsync(Expression<Func<User, bool>> predicate = null);
        Task<User> GetByIdAsync(string id);
        Task<List<User>> GetAllAsync(Expression<Func<User, bool>> predicate = null);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(string id);
    }
}
