using CodeRoom.Api.Projects.Models;

namespace CodeRoom.Api.Projects;

public class ProjectInvite
{
    public int Id { get; set; }
    public required string TokenHash { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public Roles Role { get; set; } = Roles.Viewer;
    public DateTime CreatedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}