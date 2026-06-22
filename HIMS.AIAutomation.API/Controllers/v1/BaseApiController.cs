using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.AIAutomation.API.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        protected string GetClientIpAddress() =>
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "::1";

        protected string GetConnectionId() =>
            HttpContext.Connection.Id ?? "Unknown";

        protected Guid GetUserId()
        {
            var userIdClaim = User.FindFirst("uid") ?? User.FindFirst("userId");
            return userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId)
                ? userId : Guid.Empty;
        }

        protected int GetBusinessLocationId()
        {
            return Request.Headers.TryGetValue("X-Business-Location-Id", out var locationId)
                && int.TryParse(locationId, out var id) ? id : 1;
        }

        protected int GetQuarterId()
        {
            return Request.Headers.TryGetValue("X-Quarter-Id", out var quarterId)
                && int.TryParse(quarterId, out var id) ? id : 4;
        }
    }
}
