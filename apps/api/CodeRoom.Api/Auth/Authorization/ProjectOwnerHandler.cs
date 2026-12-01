using System.Security.Claims;
using CodeRoom.Api.Projects.Models;
using CodeRoom.Api.Projects.Services;
using Microsoft.AspNetCore.Authorization;

namespace CodeRoom.Api.Auth.Authorization;

public sealed class ProjectOwnerHandler(IProjectMemberService projectMemberService) : AuthorizationHandler<ProjectOwnerRequirement, int>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ProjectOwnerRequirement requirement, int projectId)
    {
        var guestIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var cancellationToken = CancellationToken.None;
        if (int.TryParse(guestIdClaim, out var guestId))
        {
            var role = await projectMemberService.GetRoleAsync(projectId, guestId, cancellationToken);
            if (role == Roles.Owner)
            {
                context.Succeed(requirement);
            }
        }
    }
}
