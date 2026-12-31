using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TwitterClone.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            // Only call this inside [Authorize] actions - the token is guaranteed there
            var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.Parse(sub!);
        }
    }
}
