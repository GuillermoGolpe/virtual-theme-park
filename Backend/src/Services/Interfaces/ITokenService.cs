using DTO.Response;

namespace Services.Interfaces;

public interface ITokenService
{
    string GenerateToken(UserForTokenGenerationResponse user);
}
