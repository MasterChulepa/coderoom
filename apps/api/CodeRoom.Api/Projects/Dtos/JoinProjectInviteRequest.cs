using System.ComponentModel.DataAnnotations;

namespace CodeRoom.Api.Projects.Dtos;

public class JoinProjectInviteRequest
{
    [Required]
    public required string Token { get; set; }
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string DisplayName { get; set; }
}