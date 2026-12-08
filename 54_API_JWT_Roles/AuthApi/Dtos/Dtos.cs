using System.ComponentModel.DataAnnotations;

namespace AuthApi.Dtos;

public record RegisterRequest(
    [Required, EmailAddress] string Email,
    [Required, StringLength(100, MinimumLength = 2)] string UserName,
    [Required, StringLength(100, MinimumLength = 6)] string Password);

public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);

public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserDto User);

public record UserDto(int Id, string Email, string UserName, IEnumerable<string> Roles);

public record RoleDto(int Id, string Name, string? Description, int UsersCount);

public record RoleRequest([Required, StringLength(50, MinimumLength = 2)] string Name, [StringLength(250)] string? Description);
