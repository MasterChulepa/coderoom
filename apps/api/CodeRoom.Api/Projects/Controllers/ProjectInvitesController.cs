using CodeRoom.Api.Auth.Authorization;
using CodeRoom.Api.Projects.Dtos;
using CodeRoom.Api.Projects.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeRoom.Api.Projects.Controllers;

[ApiController]
[Route("api/projects/{projectId:int}/invites")]
public class ProjectInvitesController(IProjectInviteService projectInviteService, IAuthorizationService authorizationService) : ControllerBase
{
    [Authorize(Policy = "Guest")]
    [HttpPost(Name = "CreateProjectInvite")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<CreateProjectInviteResponse>> CreateProjectInviteAsync([FromRoute] int projectId, CreateProjectInviteRequest request, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync(projectId, ProjectPolicies.Owner)) return NotFound();

        var response = await projectInviteService.CreateProjectInviteAsync(projectId, request, cancellationToken);
        if (response is null) return NotFound();
        return StatusCode(StatusCodes.Status201Created, response);

    }

    private async Task<bool> IsAuthorizedAsync(int id, string policyName)
    {
        var authorization = await authorizationService.AuthorizeAsync(User, id, policyName);
        return authorization.Succeeded;
    }

}