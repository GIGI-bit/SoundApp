using MusicService.Core.DataAccess;
using MusicService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicService.DataAccessLayer.Dal
{
    public interface ICommentDal : IEntityRepository<Comment>
    {
    }
}
