using MusicService.Core.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MusicService.Models
{
    public class Artist : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public string DebutName { get; set; }
        // Navigation
        public virtual ICollection<Song> Songs { get; set; } = new List<Song>();
    }
}
