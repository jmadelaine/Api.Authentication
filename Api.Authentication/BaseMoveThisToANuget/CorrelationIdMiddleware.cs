using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System;
using System.Threading.Tasks;

namespace Api.BaseMoveThisToANuget
{
    public class CorrelationIdMiddleware
    {
        private readonly string _headerKey = "X-Correlation-ID";
        private readonly RequestDelegate _next;

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
        }

        public Task Invoke(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue(_headerKey, out StringValues correlationId))
            {
                // Logged as RequestId
                context.TraceIdentifier = correlationId;

                // add Correlation ID to response
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers.Add(_headerKey, new[] { context.TraceIdentifier });
                    return Task.CompletedTask;
                });
            }

            return _next(context);
        }
    }
}
