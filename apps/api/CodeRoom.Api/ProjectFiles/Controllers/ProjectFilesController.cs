using CodeRoom.Api.Auth.Authorization;
using CodeRoom.Api.ProjectFiles.Dtos;
using CodeRoom.Api.ProjectFiles.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeRoom.Api.ProjectFiles.Controllers;

[ApiController]
[Route("api/projects/{projectId:int}/files")]
public class ProjectFilesController(IProjectFileService projectFileService, IAuthorizationService authorizationService) : ControllerBase
{
    [Authorize(Policy = "Guest")]
    [HttpGet(Name = "GetProjectFiles")]
    public async Task<ActionResult<ProjectFileResponse[]>> GetProjectFiles(int projectId, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync(projectId, ProjectPolicies.Read)) return NotFound();
        var projectFiles = await projectFileService.GetProjectFilesAsync(projectId, cancellationToken);
        return projectFiles;
    }

    [Authorize(Policy = "Guest")]
    [HttpPost(Name = "CreateProjectFile")]
    public async Task<ActionResult<ProjectFileResponse>> CreateProjectFile([FromRoute] int projectId, [FromBody] CreateProjectFileRequest request, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync(projectId, ProjectPolicies.Write)) return NotFound();
        var createdProjectFile = await projectFileService.CreateProjectFileAsync(projectId, request, cancellationToken);
        if (createdProjectFile is null)
        {
            return NotFound();
        }
        return CreatedAtAction(nameof(GetProjectFile), new { projectId, fileId = createdProjectFile.Id }, createdProjectFile);
    }

    [Authorize(Policy = "Guest")]
    [HttpGet("{fileId:int}", Name = "GetProjectFile")]
    public async Task<ActionResult<ProjectFileResponse>> GetProjectFile([FromRoute] int projectId, [FromRoute] int fileId, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync(projectId, ProjectPolicies.Read)) return NotFound();
        var projectFile = await projectFileService.GetProjectFileAsync(projectId, fileId, cancellationToken);

        if (projectFile is null)
        {
            return NotFound();
        }

        return Ok(projectFile);
    }

    [Authorize(Policy = "Guest")]
    [HttpPut("{fileId:int}/content", Name = "UpdateProjectFile")]
    public async Task<ActionResult<ProjectFileResponse>> UpdateProjectFile([FromRoute] int projectId, [FromRoute] int fileId, [FromBody] UpdateProjectFileRequest request, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync(projectId, ProjectPolicies.Write)) return NotFound();
        var updatedProjectFile = await projectFileService.UpdateProjectFileAsync(projectId, fileId, request, cancellationToken);

        if (updatedProjectFile is null)
        {
            return NotFound();
        }

        return Ok(updatedProjectFile);
    }

    [Authorize(Policy = "Guest")]
    [HttpDelete("{fileId:int}", Name = "DeleteProjectFile")]
    public async Task<ActionResult> DeleteProjectFile([FromRoute] int projectId, [FromRoute] int fileId, CancellationToken cancellationToken)
    {
        if (!await IsAuthorizedAsync(projectId, ProjectPolicies.Write)) return NotFound();
        var deleted = await projectFileService.DeleteProjectFileAsync(projectId, fileId, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    private async Task<bool> IsAuthorizedAsync(int id, string policyName)
    {
        var authorization = await authorizationService.AuthorizeAsync(User, id, policyName);
        return authorization.Succeeded;
    }

}
