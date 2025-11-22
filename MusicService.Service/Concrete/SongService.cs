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
    public class SongService : ISongService
    {
        private ISongDal _songDal;
        public SongService(ISongDal songDal)
        {
            _songDal = songDal;
            
        }
        public async Task AddAsync(Song entity)
        {

            await _songDal.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var song = await _songDal.GetByIdAsync(id);
            await _songDal.DeleteAsync(song);
        }

        public async Task<List<Song>> GetAllAsync(Expression<Func<Song, bool>> predicate = null)
        {
            return await _songDal.GetAllAsync(predicate);
        }

        public async Task<Song> GetAsync(Expression<Func<Song, bool>> predicate = null)
        {
            return await _songDal.GetAsync(predicate);
        }

        public async Task<Song> GetByIdAsync(int id)
        {
            return await _songDal.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Song entity)
        {
            await _songDal.UpdateAsync(entity);
        }
    }
}
