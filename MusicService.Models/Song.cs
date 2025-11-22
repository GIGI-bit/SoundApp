using MusicService.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicService.Models
{
    public class Song : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }
        public string CoverPath { get; set; }
        public string MusicPath { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsLiked { get; set; }

        [ForeignKey(nameof(Artist))]
        public int ArtistId { get; set; }

        // Navigation
        public virtual Artist Artist { get; set; }
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
