using System.Security.Claims;
namespace CodeRoom.Api.Auth.Extensions;

public static class ClaimsPrincipalExtensions
{
    extension(ClaimsPrincipal user)
    {
        public int? GetUserId()
        {
            var value = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(value, out var guestId) ? guestId : null;
        }
    }
}