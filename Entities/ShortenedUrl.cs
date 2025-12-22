namespace shorten_url.Entities
{
    public class ShortenedUrl
    {
        public int Id { get; set; }
        public string LongUrl { get; set; } = string.Empty;

        // tambien podemos mantener la shortUrl o solo el codigo unico para esa shorturl

        public string ShortUrl { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public DateTime CreatedOnUtc { get; set; }
    }
}
 