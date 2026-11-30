using CodeRoom.Api.Data;
using CodeRoom.Api.Projects.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeRoom.Api.Projects.Services;

public class ProjectMemberService(CodeRoomDbContext _dbContext) : IProjectMemberService
{
    public async Task<Roles?> GetRoleAsync(int projectId, int guestId, CancellationToken cancellationToken)
    {
        var pm = await _dbContext.ProjectMembers.FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.GuestId == guestId, cancellationToken);
        return pm?.Role;
    }

    public async Task<bool> IsMemberAsync(int projectId, int guestId, CancellationToken cancellationToken)
    {
        return await _dbContext.ProjectMembers.AnyAsync(pm => pm.ProjectId == projectId && pm.GuestId == guestId, cancellationToken);
    }
}