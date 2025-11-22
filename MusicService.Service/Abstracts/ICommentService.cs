using MusicService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MusicService.Service.Abstracts
{
    public interface ICommentService
    {

        Task<Comment> GetAsync(Expression<Func<Comment, bool>> predicate = null);
        Task<Comment> GetByIdAsync(int id);
        Task<List<Comment>> GetAllAsync(Expression<Func<Comment, bool>> predicate = null);
        Task AddAsync(Comment entity);
        Task UpdateAsync(Comment entity);
        Task DeleteAsync(int id);
    }
}
