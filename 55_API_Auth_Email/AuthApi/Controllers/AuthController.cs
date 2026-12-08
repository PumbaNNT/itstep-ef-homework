using System.Security.Claims;
using AuthApi.Dtos;
using AuthApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService auth, IUserService users) : ControllerBase
{
    // Реєстрація: повертає JWT одразу після створення користувача
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request) =>
        await auth.RegisterAsync(request);

    // Логін: у JWT додаються ролі користувача
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request) =>
        await auth.LoginAsync(request);

    // Хто я: дані з токена (видно ролі)
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<object>> Me()
    {
        int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await users.GetByIdAsync(id);
        var tokenRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value);
        return new { user, tokenRoles };
    }
}
