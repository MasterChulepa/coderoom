using System.ComponentModel.DataAnnotations;

namespace CodeRoom.Api.Projects.Dtos;

public class CreateProjectInviteRequest
{
    [Required]
    [Range(0, 1)]
    public required int Role { get; set; }
}