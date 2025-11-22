using Microsoft.AspNetCore.Mvc.ApplicationModels;
using MusicService.DataAccessLayer.Dal;
using MusicService.Models;
using MusicService.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MusicService.Service.Concrete
{
    public class CommentService : ICommentService
    {
        private ICommentDal _commentDal;



        public async Task AddAsync(Comment entity)
        {
            await _commentDal.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var comment = await _commentDal.GetByIdAsync(id);
            await _commentDal.DeleteAsync(comment);
        }

        public async Task<List<Comment>> GetAllAsync(Expression<Func<Comment, bool>> predicate = null)
        {
            return await _commentDal.GetAllAsync(predicate);
        }

        public async Task<Comment> GetAsync(Expression<Func<Comment, bool>> predicate = null)
        {
            return await _commentDal.GetAsync(predicate);
        }

        public async Task<Comment> GetByIdAsync(int id)
        {
            return await _commentDal.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Comment entity)
        {
            await _commentDal.UpdateAsync(entity);
        }
    }
}
