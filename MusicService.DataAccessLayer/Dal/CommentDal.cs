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
    public class CommentDal:EntityRepository<Music_DB,Comment>,ICommentDal

    {

        private readonly Music_DB _db;
        public CommentDal(Music_DB context, Music_DB db) : base(context)
        {
            _db = db;
        }

    }
}
