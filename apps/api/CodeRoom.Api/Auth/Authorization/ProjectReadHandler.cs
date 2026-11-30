using System.Security.Claims;
using CodeRoom.Api.Projects.Services;
using Microsoft.AspNetCore.Authorization;

namespace CodeRoom.Api.Auth.Authorization;

public sealed class ProjectReadHandler(IProjectMemberService _projectMemberService) : AuthorizationHandler<ProjectReadRequirement, int>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ProjectReadRequirement requirement, int projectId)
    {
        var guestIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(guestIdClaim, out var guestId))
        {
            if (await _projectMemberService.IsMemberAsync(projectId, guestId, CancellationToken.None) != true) return;
            context.Succeed(requirement);
        }
    }
}