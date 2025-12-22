using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using shorten_url.DBContext;
using shorten_url.Entities;
using shorten_url.Extensions;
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
            builder.Services.AddDbContext<AppDBContext>(opts => opts.UseSqlite(builder.Configuration.GetConnectionString("cadena")));
            /// service scope   
            builder.Services.AddScoped<UrlShorteningService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.ApplyMigrations();

            app.MapPost("api/shorten", async (
                ShortenUrlRequest request, //la url que ingresada por el cliente
                UrlShorteningService shorteningService, //logica 
                //AppDBContext dbContext,
                HttpContext httpContext) => //httpcontext damos la forma a nuestra uri
            {
                // validamos que es un uri apropiada
                if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
                { 
                    return Results.BadRequest("The specified URL is invalid");
                }

                var result = await shorteningService.GetOrCreateShortUrl(request.Url, "http", "localhost:5199");
                return Results.Ok(result);
                //var code = await shorteningService.GenerateUniqueCode();
                
                //var longUrl = await shorteningService.CheckLongUrlExist(request.Url);
                
                //var shortenedUrl = new ShortenedUrl
                //{
                //    LongUrl = request.Url,
                //    Code = code,

                //    //importante
                //    ShortUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/api/{code}",
                //    CreatedOnUtc = DateTime.Now
                //};

                //dbContext.ShortenedUrls.Add(shortenedUrl);
                //await dbContext.SaveChangesAsync();

                //return Results.Ok(shortenedUrl.ShortUrl);
            });

            app.MapGet("api/{code}", async (string code, UrlShorteningService service) =>
            {
                var shortenedUrl = await service.GetLongUrl(code);

                if (shortenedUrl == null)
                    return Results.NotFound("The short URL does not exist.");

                return Results.Redirect(shortenedUrl);
            });

            //app.MapControllers();
            //app.UseAuthorization();
            app.UseHttpsRedirection();

            app.Run();
        }
    }
}
