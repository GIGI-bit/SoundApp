using MusicService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MusicService.Service.Abstracts
{
    public interface ISongService
    {
        Task<Song> GetAsync(Expression<Func<Song, bool>> predicate = null);
        Task<Song> GetByIdAsync(int id);
        Task<List<Song>> GetAllAsync(Expression<Func<Song, bool>> predicate = null);
        Task AddAsync(Song entity);
        Task UpdateAsync(Song entity);
        Task DeleteAsync(int id);
    }
}
