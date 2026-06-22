using System.Security.Claims;

namespace HIMS.AIAutomation.API.Extensions
{
    /// <summary>
    /// Extension methods for ClaimsPrincipal to extract user context from JWT claims
    /// </summary>
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>
        /// Extracts the user ID from JWT claims
        /// </summary>
        /// <param name="principal">The claims principal</param>
        /// <returns>User ID as Guid, or Guid.Empty if not found or invalid</returns>
        public static Guid GetUserId(this ClaimsPrincipal principal)
        {
            var userIdClaim = principal.FindFirst("uid") ?? principal.FindFirst("userId");
            return userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId)
                ? userId 
                : Guid.Empty;
        }

        /// <summary>
        /// Extracts the business location ID from JWT claims
        /// </summary>
        /// <param name="principal">The claims principal</param>
        /// <returns>Business location ID as int, or 0 if not found or invalid</returns>
        public static int GetBusinessLocationId(this ClaimsPrincipal principal)
        {
            var locationClaim = principal.FindFirst("businessLocationId") ?? principal.FindFirst("locationId");
            return locationClaim != null && int.TryParse(locationClaim.Value, out var locationId)
                ? locationId
                : 0;
        }

        /// <summary>
        /// Extracts the quarter ID from JWT claims
        /// </summary>
        /// <param name="principal">The claims principal</param>
        /// <returns>Quarter ID as int, or 0 if not found or invalid</returns>
        public static int GetQuarterId(this ClaimsPrincipal principal)
        {
            var quarterClaim = principal.FindFirst("quarterId") ?? principal.FindFirst("quarter");
            return quarterClaim != null && int.TryParse(quarterClaim.Value, out var quarterId)
                ? quarterId
                : 0;
        }
    }
}
