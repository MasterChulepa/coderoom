using System.Security.Claims;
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
        if (GetGuestId() is int guestId)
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


    private int? GetGuestId()
    {
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(guestIdClaim, out var guestId))
        {
            return guestId;
        }
        else
            return null;
    }
}