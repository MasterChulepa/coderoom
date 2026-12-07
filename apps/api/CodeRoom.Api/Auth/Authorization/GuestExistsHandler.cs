
using System.Security.Claims;
using CodeRoom.Api.Auth.Extensions;
using CodeRoom.Api.Auth.Services;
using Microsoft.AspNetCore.Authorization;

namespace CodeRoom.Api.Auth.Authorization;

public sealed class GuestExistsHandler(IAuthService authService) : AuthorizationHandler<GuestExistsRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, GuestExistsRequirement requirement)
    {
        var user = context.User;
        var cancellationToken = CancellationToken.None;
        if (user.Identity?.IsAuthenticated != true) return;
        if (user.GetUserId() is int guestId && await authService.GuestExistsAsync(guestId, cancellationToken))
        {
            context.Succeed(requirement);
        }
    }
}