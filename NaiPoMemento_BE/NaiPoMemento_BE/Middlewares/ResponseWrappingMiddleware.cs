using System.Text.Json;

namespace NaiPoMemento_BE.Middlewares
{
    public class ResponseWrappingMiddleware
    {
        private readonly RequestDelegate _next;
        public ResponseWrappingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var originalBodyStream = context.Response.Body;
            using (var responseBody = new MemoryStream())
            {
                context.Response.Body = responseBody;
                await _next(context);
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                var wrappedResponse = new
                {
                    Success = context.Response.StatusCode >= 200 && context.Response.StatusCode < 300,
                    StatusCode = context.Response.StatusCode,
                    Message = context.Response.StatusCode >= 200 && context.Response.StatusCode < 300 ? "Request successful." : "An error occurred.",
                    Data = string.IsNullOrWhiteSpace(responseText) ? null : JsonSerializer.Deserialize<object>(responseText)
                };
                context.Response.ContentType = "application/json";
                context.Response.Body = originalBodyStream;
                var jsonResponse = JsonSerializer.Serialize(wrappedResponse);
                await context.Response.WriteAsync(jsonResponse);
            }
        }
    }
}
