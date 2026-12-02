namespace CodeRoom.Api.Projects.Dtos;

public class CreateProjectInviteResponse
{
    public int Id { get; set; }
    public required string Token { get; set; }
}