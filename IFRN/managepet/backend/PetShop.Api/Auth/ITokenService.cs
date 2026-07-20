using PetShop.Domain;

namespace PetShop.Api.Auth;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(Usuario usuario);
}
