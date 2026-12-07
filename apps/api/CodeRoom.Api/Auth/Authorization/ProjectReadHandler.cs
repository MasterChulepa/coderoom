using CodeRoom.Api.Auth.Extensions;
using CodeRoom.Api.Projects.Services;
using Microsoft.AspNetCore.Authorization;

namespace CodeRoom.Api.Auth.Authorization;

public sealed class ProjectReadHandler(IProjectMemberService projectMemberService) : AuthorizationHandler<ProjectReadRequirement, int>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ProjectReadRequirement requirement, int projectId)
    {
        if (context.User.GetUserId() is int guestId)
        {
            if (!await projectMemberService.IsMemberAsync(
                projectId, guestId, CancellationToken.None))
            {
                return;
            }

            context.Succeed(requirement);
        }
    }
}