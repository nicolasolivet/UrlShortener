using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using shorten_url.DBContext;
using shorten_url.Models;
using shorten_url.Services;

namespace shorten_url.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ShortenUrlController : ControllerBase
    {
        private readonly UrlShorteningService _service;

        public ShortenUrlController(UrlShorteningService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("shorten")]
        public async Task<ActionResult> Create([FromBody]ShortenUrlRequest request)         
        {
            //validamos que es un uri apropiada
            if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
            {
                return BadRequest("The specified URL is invalid");
            }

            var shortUrl = await _service.GetOrCreateShortUrl(request.Url, "http", "localhost:5199");
            //return Ok(shortUrl);
            //return Ok(new { shortUrl });
            return Ok(new { shortUrl = shortUrl});
        }

        [HttpGet]
        [Route("get/{code}")]
        public async Task<ActionResult> RedirectToLink(string code)
        {
            var shortenedUrl = await _service.GetLongUrl(code);

            if (shortenedUrl == null)
                return NotFound("The short URL does not exist.");

            return Redirect(shortenedUrl);

            //// status code:302
            ////return Results.Redirect(longUrl, permanent: false, preserveMethod: true);
        }
    }
}
