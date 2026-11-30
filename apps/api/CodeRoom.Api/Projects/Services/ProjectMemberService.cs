using CodeRoom.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeRoom.Api.Projects.Services;

public class ProjectMemberService(CodeRoomDbContext _dbContext) : IProjectMemberService
{
    public async Task<bool> IsMemberAsync(int projectId, int guestId, CancellationToken cancellationToken)
    {
        return await _dbContext.ProjectMembers.AnyAsync(pm => pm.ProjectId == projectId && pm.GuestId == guestId, cancellationToken);
    }
}