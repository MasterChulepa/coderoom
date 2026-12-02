using System.Security.Cryptography;
using System.Text;
using CodeRoom.Api.Data;
using CodeRoom.Api.Projects.Dtos;
using CodeRoom.Api.Projects.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CodeRoom.Api.Projects.Services;

public class ProjectInviteService(CodeRoomDbContext dbContext) : IProjectInviteService
{
    public async Task<CreateProjectInviteResponse?> CreateProjectInviteAsync(int projectId, CreateProjectInviteRequest request, CancellationToken cancellationToken)
    {

        var role = (Roles)request.Role;

        if (role is not (Roles.Viewer or Roles.Editor))
        {
            throw new ArgumentException(
                "An invitation can only grant the Viewer or Editor role.",
                nameof(request));
        }
        var token = WebEncoders.Base64UrlEncode(
            RandomNumberGenerator.GetBytes(32));

        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        var projectInvite = new ProjectInvite
        {
            ProjectId = projectId,
            Role = role,
            TokenHash = tokenHash,
        };

        dbContext.ProjectInvites.Add(projectInvite);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx && pgEx.SqlState == PostgresErrorCodes.ForeignKeyViolation && pgEx.ConstraintName == "FK_ProjectInvites_Projects_ProjectId")
        {
            dbContext.Entry(projectInvite).State = EntityState.Detached;
            return null;
        }


        return new CreateProjectInviteResponse { Token = token, Id = projectInvite.Id };
    }
}