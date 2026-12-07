using CodeRoom.Api.Auth.Extensions;
using CodeRoom.Api.Projects.Dtos;
using CodeRoom.Api.Projects.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeRoom.Api.Projects.Controllers;

[ApiController]
[Route("/api/project-invites/join")]
public class ProjectJoinController(IProjectInviteService projectInviteService) : ControllerBase
{
    [Authorize("Guest")]
    [HttpPost(Name = "JoinProject")]
    public async Task<ActionResult<JoinProjectInviteResponse>> JoinAsync(JoinProjectInviteRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is int guestId)
        {
            var response = await projectInviteService.JoinAsync(request, guestId, cancellationToken);
            if (response is null)
            {
                return NotFound();
            }
            return Ok(response);
        }
        return Unauthorized();
    }
}