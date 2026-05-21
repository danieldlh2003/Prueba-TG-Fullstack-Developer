using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Application.Interfaces.Persistence;

public interface IUserRepository
{
    Task<UserAccount?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
