using System.ComponentModel.DataAnnotations;

namespace MusicService.API.DTO
{
    public class SongGetDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }
        public string CoverPath { get; set; }
        public string MusicPath { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ArtistName { get; set; }
        public bool isLiked { get; set; }
    }
}
