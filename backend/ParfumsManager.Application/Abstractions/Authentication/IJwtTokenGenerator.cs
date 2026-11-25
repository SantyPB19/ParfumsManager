
namespace ParfumsManager.Application.Abstractions.Authentication;

public interface IJwtTokenGenerator
{
    string GenerarToken(IdentityUserResult usuario);
}
