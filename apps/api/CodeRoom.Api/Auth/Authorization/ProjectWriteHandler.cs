using System.Security.Claims;
using CodeRoom.Api.Projects.Models;
using CodeRoom.Api.Projects.Services;
using Microsoft.AspNetCore.Authorization;

namespace CodeRoom.Api.Auth.Authorization;


public sealed class ProjectWriteHandler(IProjectMemberService projectMemberService) : AuthorizationHandler<ProjectWriteRequirement, int>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ProjectWriteRequirement requirement, int projectId)
    {
        var guestIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var cancellationToken = CancellationToken.None;
        if (int.TryParse(guestIdClaim, out var guestId))
        {
            var role = await projectMemberService.GetRoleAsync(projectId, guestId, cancellationToken);
            if (role is Roles.Editor or Roles.Owner)
            {
                context.Succeed(requirement);
            }
        }
    }
}