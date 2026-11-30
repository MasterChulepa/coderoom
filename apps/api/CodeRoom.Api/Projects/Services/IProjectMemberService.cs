using CodeRoom.Api.Projects.Models;

namespace CodeRoom.Api.Projects.Services;

public interface IProjectMemberService
{
    public Task<bool> IsMemberAsync(int projectId, int guestId, CancellationToken cancellationToken);

    public Task<Roles?> GetRoleAsync(int projectId, int guestId, CancellationToken cancellationToken);
}