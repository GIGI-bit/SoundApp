using MusicService.Core;
using MusicService.Core.DataAccess;
using MusicService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicService.DataAccessLayer.Dal
{
    public class SongDal:EntityRepository<Music_DB,Song>,ISongDal

    {

        private readonly Music_DB _db;
        public SongDal(Music_DB context, Music_DB db) : base(context)
        {
            _db = db;
        }


    }
}
