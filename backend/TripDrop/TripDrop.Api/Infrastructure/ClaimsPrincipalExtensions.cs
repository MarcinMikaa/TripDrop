using System.Security.Claims;
using TripDrop.Application.Common.Exceptions;

namespace TripDrop.Api.Infrastructure
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            return user.GetUserIdOrNull()
                ?? throw new AuthenticationFailedException("Nieprawidłowy token. Zaloguj się ponownie.");
        }

        public static Guid? GetUserIdOrNull(this ClaimsPrincipal user)
        {
            var claim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(claim, out var userId) ? userId : null;
        }
    }
}
