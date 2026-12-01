using CodeRoom.Api.Auth.Authorization;
using Microsoft.AspNetCore.Mvc;
using CodeRoom.Api.Projects.Dtos;
using CodeRoom.Api.Projects.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CodeRoom.Api.Projects.Controllers;

[ApiController]
[Route("api/projects")]

public class ProjectsController(IProjectService projectService, IAuthorizationService authorizationService) : ControllerBase
{
    [Authorize(Policy = "Guest")]
    [HttpGet(Name = "GetProjects")]
    public async Task<ActionResult<ProjectResponse[]>> Get(CancellationToken cancellationToken)
    {
        if (GetGuestId() is int guestId)
        {
            var projects = await projectService.GetProjectsAsync(guestId, cancellationToken);
            return Ok(projects.Select(p => new ProjectResponse { Id = p.Id, Name = p.Name }));
        }
        return Unauthorized();

    }

    [Authorize(Policy = "Guest")]
    [HttpGet("{id}", Name = "GetProject")]
    public async Task<ActionResult<ProjectResponse>> GetProject(int id, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync(id, ProjectPolicies.Read)) return NotFound();

        var project = await projectService.GetProjectByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }
        return Ok(new ProjectResponse { Id = project.Id, Name = project.Name });
    }

    [Authorize(Policy = "Guest")]
    [HttpPost(Name = "CreateProject")]
    public async Task<ActionResult<ProjectResponse>> Create(CreateProjectRequest request, CancellationToken cancellationToken)
    {
        if (GetGuestId() is int guestId)
        {
            var project = await projectService.CreateProjectAsync(request, guestId, cancellationToken);
            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, new ProjectResponse { Id = project.Id, Name = project.Name });
        }

        return Unauthorized();
    }


    [Authorize(Policy = "Guest")]
    [HttpPut("{id}", Name = "UpdateProject")]
    public async Task<ActionResult<ProjectResponse>> Update(int id, UpdateProjectRequest request, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync(id, ProjectPolicies.Owner)) return NotFound();

        var project = await projectService.UpdateProjectAsync(id, request, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }
        return Ok(new ProjectResponse { Id = project.Id, Name = project.Name });
    }

    [Authorize(Policy = "Guest")]
    [HttpDelete("{id}", Name = "DeleteProject")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync(id, ProjectPolicies.Owner)) return NotFound();

        var result = await projectService.DeleteProjectAsync(id, cancellationToken);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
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

    private async Task<bool> IsAuthorizedAsync(int id, string policyName)
    {
        var authorization = await authorizationService.AuthorizeAsync(User, id, policyName);
        return authorization.Succeeded;
    }
}
