using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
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
            string policy = "MyPolicy";

            var builder = WebApplication.CreateBuilder(args);
            
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            
            /// conexion database
            builder.Services.AddDbContext<AppDBContext>(opts => opts.UseSqlite(builder.Configuration.GetConnectionString("cadena")));
            /// service scope   
            builder.Services.AddScoped<UrlShorteningService>();
            
            /// CORS
            builder.Services.AddCors(opts =>
            {
                opts.AddPolicy(name: policy, build =>
                {
                    build.SetIsOriginAllowed(origin => new Uri(origin).Host == "localhost").AllowAnyHeader().AllowAnyMethod();
                });
            });

            var app = builder.Build();

            /// apply CORS
            app.UseCors(policy);

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.ApplyMigrations();

            //app.MapPost("api/v1/shorten", async (
            //    [FromBody] ShortenUrlRequest request, //la url que ingresada por el cliente
            //    UrlShorteningService shorteningService, //logica 
            //    HttpContext httpContext) => //httpcontext damos la forma a nuestra uri
            //{
            //    // validamos que es un uri apropiada
            //    if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
            //    { 
            //        return Results.BadRequest("The specified URL is invalid");
            //    }

            //    var result = await shorteningService.GetOrCreateShortUrl(request.Url, "http", "localhost:5199");
            //    return Results.Ok(result);
            //});

            //app.MapGet("api/v1/get/{code}", async (string code, UrlShorteningService service) =>
            //{
            //    var shortenedUrl = await service.GetLongUrl(code);

            //    if (shortenedUrl == null)
            //        return Results.NotFound("The short URL does not exist.");

            //    return Results.Redirect(shortenedUrl);

            //    //// status code:302
            //    //return Results.Redirect(longUrl, permanent: false, preserveMethod: true);
            //});

            //app.MapGet("api/v1/getUrls", async (AppDBContext context) =>
            //{
            //    return await context.ShortenedUrls.Select(s => new ShortUrlResponse
            //    {
            //        LongUrl = s.LongUrl,
            //        ShortUrl = s.ShortUrl
            //    }).ToListAsync();
            //});

            app.MapControllers();
            //app.UseAuthorization();
            app.UseHttpsRedirection();

            app.Run();
        }
    }
}
