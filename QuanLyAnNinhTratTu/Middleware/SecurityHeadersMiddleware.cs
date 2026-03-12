namespace QuanLyAnNinhTratTu.Middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
            context.Response.Headers.Append("X-Frame-Options", "DENY"); // Chống Clickjacking
            context.Response.Headers.Append("X-XSS-Protection", "1; mode=block"); // Chống XSS
            context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");

            await _next(context);
        }
    }
}
