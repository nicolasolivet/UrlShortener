using Microsoft.EntityFrameworkCore;
using shorten_url.DBContext;
using shorten_url.Entities;
using shorten_url.Models;

namespace shorten_url.Services
{
    public class UrlShorteningService
    {
        public const int numberOfChars = 7;
        private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUWXYZabcdefghijklmnopqrstuwxyz0123456789";

        private readonly Random _rndm = new ();
        private readonly AppDBContext _context;

        public UrlShorteningService(AppDBContext context) { _context = context; }

        public async Task<string> GenerateUniqueCode()
        {
            var codeChars = new char[numberOfChars];

            while (true)
            {
                for (int w = 0; w < numberOfChars; w++)
                {
                    int randomIndex = _rndm.Next(Alphabet.Length - 1);
                    codeChars[w] = Alphabet[randomIndex];
                }

                var code = new string(codeChars);

                if(!await _context.ShortenedUrls.AnyAsync(s => s.Code == code))
                {
                    return code;
                }
            }
        }

        public async Task<string> GetOrCreateShortUrl(string longUrl, string scheme, string host)
        {
            //si ya existe reg con longUrl, devuelve la shortUrl ya creada
            var existinglongUrl = await _context.ShortenedUrls.FirstOrDefaultAsync(x => x.LongUrl == longUrl);

            if (existinglongUrl != null)
            {
                return existinglongUrl.ShortUrl;
            }

            var code = await GenerateUniqueCode();

            var shortenedUrl = new ShortenedUrl
            {
                LongUrl = longUrl,
                Code = code,

                // IMPORTANTE //
                //ShortUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/api/{code}"
                ShortUrl = $"{scheme}://{host}/api/v1/get/{code}",
                CreatedOnUtc = DateTime.UtcNow
            };

            //var response = new ShortUrlResponse;
            //response.LongUrl = 
            //response.ShortUrl = 

            _context.ShortenedUrls.Add(shortenedUrl);
            await _context.SaveChangesAsync();

            return shortenedUrl.ShortUrl;

        }

        public async Task<string> GetLongUrl(string code)
        {
            var shortenedUrl = await _context.ShortenedUrls.FirstOrDefaultAsync(s => s.Code == code);

            return shortenedUrl.LongUrl;
        }

        //public async Task<IEnumerable> GetAllUrls()
        //{
        //    var urls = _context.ShortenedUrls.Select(u => new ShortUrlResponse)
        //}
    }
}
