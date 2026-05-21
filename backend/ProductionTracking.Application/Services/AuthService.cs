using ProductionTracking.Application.DTOs.Auth;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Application.Interfaces.Security;
using ProductionTracking.Domain.Exceptions;

namespace ProductionTracking.Application.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new BusinessRuleException("Credenciales inválidas.");

        var token = _jwtTokenService.GenerateToken(user);
        var expires = DateTime.UtcNow.AddHours(8);

        return new LoginResponseDto(token, expires, user.Id, user.Username, user.DisplayName, user.RoleCode);
    }
}
