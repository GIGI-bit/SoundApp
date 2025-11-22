using MusicService.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicService.Models
{
    public class Comment : IEntity
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Song))]
        public int SongId { get; set; }

        public string UserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(500)]
        public string Text { get; set; }

        // Navigation
        public virtual Song Song { get; set; }
    }
}
