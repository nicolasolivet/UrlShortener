using Microsoft.EntityFrameworkCore;
using shorten_url.Entities;
using shorten_url.Services;

namespace shorten_url.DBContext
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) 
            : base(options) {}

        public DbSet<ShortenedUrl> ShortenedUrls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ShortenedUrl>(builder =>
            {
                builder.HasIndex(s => s.Code).IsUnique();
                builder.Property(s => s.Code).HasMaxLength(UrlShorteningService.numberOfChars);
            });
        }
    }
}
