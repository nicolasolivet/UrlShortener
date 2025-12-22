using Microsoft.EntityFrameworkCore;
using shorten_url.DBContext;

namespace shorten_url.Extensions
{
    public static class MigrationsExtension
    {
        public static void ApplyMigrations(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<AppDBContext>();

            dbContext.Database.Migrate();
        }
    }
}
