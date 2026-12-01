using CodeRoom.Api.Auth.Models;
using CodeRoom.Api.Data;

namespace CodeRoom.Api.Auth.Services;

public class AuthService(CodeRoomDbContext dbContext) : IAuthService
{
    public async Task<int> CreateGuestAsync(CancellationToken cancellationToken)
    {
        var guest = new Guest();
        dbContext.Guests.Add(guest);
        await dbContext.SaveChangesAsync(cancellationToken);
        return guest.Id;
    }

    public async Task<bool> GuestExistsAsync(int id, CancellationToken cancellationToken)
    {
        var guest = await dbContext.Guests.FindAsync(id, cancellationToken);
        return guest is not null;
    }
}