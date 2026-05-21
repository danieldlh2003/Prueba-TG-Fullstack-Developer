using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Application.Interfaces.Security;

public interface IJwtTokenService
{
    string GenerateToken(UserAccount user);
}
