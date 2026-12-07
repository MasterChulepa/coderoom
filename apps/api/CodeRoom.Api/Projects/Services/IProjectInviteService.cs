using CodeRoom.Api.Projects.Dtos;

namespace CodeRoom.Api.Projects.Services;

public interface IProjectInviteService
{
    public Task<CreateProjectInviteResponse?> CreateProjectInviteAsync(int projectId, CreateProjectInviteRequest request, CancellationToken cancellationToken);

    public Task<JoinProjectInviteResponse?> JoinAsync(JoinProjectInviteRequest request, int guestId, CancellationToken cancellationToken);
}