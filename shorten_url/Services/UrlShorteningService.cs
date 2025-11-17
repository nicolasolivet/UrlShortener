using Microsoft.EntityFrameworkCore;
using shorten_url.DBContext;

namespace shorten_url.Services
{
    public class UrlShorteningService
    {
        public const int numberOfChars = 7;
        private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUWXYZabcdefghijklmnopqrstuwxyz0123456789";

        private readonly Random _rndm = new Random();
        private readonly AppDBContext _dbContext;

        public UrlShorteningService(AppDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<string> GenerateUniqueCode()
        {
            var codeChars = new char[numberOfChars];
            //char[numberOfChars] codeChars; 

            while(true)
            {
                for (var i = 0; i < numberOfChars; i++)
                {
                    var randomIndex = _rndm.Next(Alphabet.Length - 1);

                    codeChars[i] = Alphabet[randomIndex];
                }

                var code = new string(codeChars);

                // we want to check if this is actually UNIQUE
                if (!await _dbContext.ShortenedUrls.AnyAsync(s => s.Code == code))
                    return code;
            }
        }



    }
}
