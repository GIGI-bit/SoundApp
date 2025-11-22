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
    public class ArtistService : IArtistService
    {
        private IArtistDal _artistDal;
        public ArtistService(IArtistDal artistDal)
        {
            _artistDal = artistDal;
        }

        public async Task AddAsync(Artist entity)
        {
            await _artistDal.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var artist = await _artistDal.GetByIdAsync(id);
            await _artistDal.DeleteAsync(artist);
        }

        public async Task<List<Artist>> GetAllAsync(Expression<Func<Artist, bool>> predicate = null)
        {
            return await _artistDal.GetAllAsync(predicate);
        }

        public async Task<Artist> GetAsync(Expression<Func<Artist, bool>> predicate = null)
        {
            return await _artistDal.GetAsync(predicate);
        }

        public async Task<Artist> GetByIdAsync(int id)
        {
            return await _artistDal.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Artist entity)
        {
            await _artistDal.UpdateAsync(entity);
        }

        public async Task<string> GetArtistDebutNameAsync(int id)
        {
            var artist = await _artistDal.GetByIdAsync(id);
            if (artist != null) return artist.DebutName;
            else return null;
        }
    }
}
