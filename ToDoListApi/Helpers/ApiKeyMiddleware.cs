using Microsoft.Extensions.Options;
using ToDoListApi.Models;

namespace ToDoListApi.Helpers
{
    public class ApiKeyMiddleware
    {
        private RequestDelegate _next;
        private const string ApikeyHeaderName = "x-api-key";
        private string validApiKey;
        public ApiKeyMiddleware(RequestDelegate next, IOptions<ApiSecurityOptions> options)
        {
            _next = next;
            validApiKey = options.Value.ApiKey;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(ApikeyHeaderName, out var apiKey) || apiKey == validApiKey)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Invalid or missing API Key");
                return;
            }
            await _next(context);
        }
    }
}
