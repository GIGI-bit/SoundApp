using MusicService.Models;
using System;
using MusicService.Core.DataAccess;
using MusicService.Core;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using MusicService.Core;

namespace MusicService.DataAccessLayer.Dal
{
    public class ArtistDal :EntityRepository<Music_DB,Artist>, IArtistDal
    {

        private readonly Music_DB _db;
        public ArtistDal(Music_DB context, Music_DB db) : base(context)
        {
            _db = db;
        }
       
    }
}
