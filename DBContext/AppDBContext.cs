using Microsoft.EntityFrameworkCore;
using shorten_url.Entities;
using shorten_url.Services;

namespace shorten_url.DBContext
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) : base(options) {}

        public DbSet<ShortenedUrl> ShortenedUrls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ShortenedUrl>(tb =>
            {
                tb.HasKey(col => col.Id);
                tb.Property(col => col.Id).ValueGeneratedOnAdd();

                tb.Property(col => col.LongUrl).HasMaxLength(100);
                tb.Property(col => col.ShortUrl).HasMaxLength(100);
                tb.HasIndex(s => s.Code).IsUnique();
                tb.Property(s => s.Code).HasMaxLength(UrlShorteningService.numberOfChars);

                tb.ToTable("ShortenedUrls");
            });


        }
    }
}
