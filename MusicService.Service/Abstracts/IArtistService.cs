using MusicService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MusicService.Service.Abstracts
{
    public interface IArtistService
    {
        Task<Artist> GetAsync(Expression<Func<Artist, bool>> predicate = null);
        Task<Artist> GetByIdAsync(int id);
        Task<List<Artist>> GetAllAsync(Expression<Func<Artist, bool>> predicate = null);
        Task AddAsync(Artist entity);
        Task UpdateAsync(Artist entity);
        Task DeleteAsync(int id);

        Task<string> GetArtistDebutNameAsync(int id);
    }
}
