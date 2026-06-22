using Serilog.Context;

namespace HIMS.AIAutomation.API.MIddleware
{
    public class CorrelationIdMiddleware
    {
        private const string HeaderName = "X-Correlation-Id";
        private readonly RequestDelegate _next;

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // 1️⃣ Read CorrelationId from header (API reuse)
            var correlationId = context.Request.Headers[HeaderName].FirstOrDefault();

            // 2️⃣ If missing, generate (safety net)
            if (string.IsNullOrWhiteSpace(correlationId))
            {
                correlationId = Guid.NewGuid().ToString();
            }

            // 3️⃣ Add to response for client visibility
            context.Response.Headers[HeaderName] = correlationId;

            // 4️⃣ Push into Serilog context
            using (LogContext.PushProperty("CorrelationId", correlationId))
            {
                await _next(context);
            }
        }
    }
}
