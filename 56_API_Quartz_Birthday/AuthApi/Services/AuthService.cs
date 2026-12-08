using AuthApi.Dtos;
using AuthApi.Entities;
using AuthApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace AuthApi.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
}

public class AuthService(
    IUserRepository users,
    IRoleRepository roles,
    IPasswordHasher<User> hasher,
    IJwtTokenService tokens) : IAuthService
{
    // Реєстрація: після успішної реєстрації одразу повертаємо JWT
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        string email = request.Email.Trim().ToLowerInvariant();
        if (await users.ExistsByEmailAsync(email))
            throw new ConflictException("Користувач з таким email уже існує");

        var userRole = await roles.GetByNameAsync(RoleNames.User)
                       ?? throw new InvalidOperationException("Роль User не створена");

        var user = new User
        {
            Email = email,
            UserName = request.UserName.Trim(),
            BirthDate = request.BirthDate,
            IsSubscribed = request.IsSubscribed
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        user.Roles.Add(userRole);
        await users.AddAsync(user);

        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await users.GetByEmailAsync(request.Email.Trim());
        if (user == null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            throw new UnauthorizedException("Невірний email або пароль");

        return CreateResponse(user);
    }

    private AuthResponse CreateResponse(User user)
    {
        var (token, expiresAt) = tokens.CreateToken(user);
        return new AuthResponse(token, expiresAt, UserMapper.ToDto(user));
    }
}

public static class UserMapper
{
    public static UserDto ToDto(User user) =>
        new(user.Id, user.Email, user.UserName, user.Roles.Select(r => r.Name).OrderBy(n => n));
}
