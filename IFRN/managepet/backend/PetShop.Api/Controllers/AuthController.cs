using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetShop.Api.Auth;
using PetShop.Api.Dtos.Auth;
using PetShop.Infrastructure.Data;

namespace PetShop.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly PetShopDbContext _db;
    private readonly ITokenService _tokenService;

    public AuthController(PetShopDbContext db, ITokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u =>
            u.NomeUsuario == request.Usuario || u.Email == request.Usuario);

        if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
        {
            return Unauthorized(new { message = "Usuário ou senha inválidos." });
        }

        var (token, expiresAt) = _tokenService.GenerateToken(usuario);

        return Ok(new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            Usuario = new UsuarioResponse
            {
                NomeUsuario = usuario.NomeUsuario,
                Email = usuario.Email,
                Role = usuario.Role,
            },
        });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UsuarioResponse>> Me()
    {
        var nomeUsuario = User.FindFirstValue(ClaimTypes.Name);
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.NomeUsuario == nomeUsuario);

        if (usuario is null)
        {
            return Unauthorized();
        }

        return Ok(new UsuarioResponse
        {
            NomeUsuario = usuario.NomeUsuario,
            Email = usuario.Email,
            Role = usuario.Role,
        });
    }
}
