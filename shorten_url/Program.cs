using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using shorten_url.DBContext;
using shorten_url.Entities;
using shorten_url.Models;
using shorten_url.Services;

namespace shorten_url
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            
            /// conexion database
            builder.Services.AddDbContext<AppDBContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("cadena")));
            /// service scope   
            builder.Services.AddScoped<UrlShorteningService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.MapPost("api/shorten", async (
                ShortenUrlRequest request,
                UrlShorteningService shorteningService,
                AppDBContext dbContext,
                HttpContext httpContext) =>
            {
                // validamos que es un uri apropiada
                if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
                { 
                    return Results.BadRequest("The specified URL is invalid");
                }

                var code = await shorteningService.GenerateUniqueCode();

                var shortenedUrl = new ShortenedUrl
                {
                    Id = Guid.NewGuid(),
                    LongUrl = request.Url,
                    Code = code,
                    ShortUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/api/{code}",
                    CreatedOnUtc = DateTime.Now
                };

                dbContext.ShortenedUrls.Add(shortenedUrl);
                await dbContext.SaveChangesAsync();

                return Results.Ok(shortenedUrl.ShortUrl);
            });

            app.MapGet("api/{code}", async (string code, AppDBContext context) =>
            {
                var shortenedUrl = await context.ShortenedUrls.FirstOrDefaultAsync(s => s.Code == code);

                if(shortenedUrl is null)
                {
                    return Results.NotFound();
                }

                return Results.Redirect(shortenedUrl.LongUrl);
            });

            //app.UseAuthorization();
            app.UseHttpsRedirection();
            //app.MapControllers();

            app.Run();
        }
    }
}
