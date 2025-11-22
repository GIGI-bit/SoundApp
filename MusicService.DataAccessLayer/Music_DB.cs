using Microsoft.EntityFrameworkCore;
using MusicService.Models;

namespace MusicService.Core
{
    public class Music_DB : DbContext
    {
        public Music_DB(DbContextOptions<Music_DB> options) : base(options)
        {
        }

        public DbSet<Artist> Artists { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=localhost,1434;Database=Music_DB;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Song>()
                .HasOne(s => s.Artist)
                .WithMany(a => a.Songs)
                .HasForeignKey(s => s.ArtistId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Song)
                .WithMany(s => s.Comments)
                .HasForeignKey(c => c.SongId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
