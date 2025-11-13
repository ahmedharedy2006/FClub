namespace FClub.Extensions
{
    public static class HttpRequestExtensions
    {
        public static string GetEncodedUrl(this HttpRequest request)
        {
            return $"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}";
        }
    }
}
