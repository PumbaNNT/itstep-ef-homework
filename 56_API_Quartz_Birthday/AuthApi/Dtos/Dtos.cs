using System.ComponentModel.DataAnnotations;

namespace AuthApi.Dtos;

public record RegisterRequest(
    [Required, EmailAddress] string Email,
    [Required, StringLength(100, MinimumLength = 2)] string UserName,
    [Required, StringLength(100, MinimumLength = 6)] string Password,
    DateOnly? BirthDate = null,
    bool IsSubscribed = false);

public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);

public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserDto User);

public record UserDto(int Id, string Email, string UserName, IEnumerable<string> Roles);

public record RoleDto(int Id, string Name, string? Description, int UsersCount);

public record RoleRequest([Required, StringLength(50, MinimumLength = 2)] string Name, [StringLength(250)] string? Description);

// ДЗ: зміна / скидання пароля, зміна email
public record ChangePasswordRequest(
    [Required] string CurrentPassword,
    [Required, StringLength(100, MinimumLength = 6)] string NewPassword);

public record ForgotPasswordRequest([Required, EmailAddress] string Email);

public record ResetPasswordRequest(
    [Required] string Token,
    [Required, StringLength(100, MinimumLength = 6)] string NewPassword);

public record ChangeEmailRequest([Required, EmailAddress] string NewEmail, [Required] string Password);

// ДЗ Quartz: профіль
public record BirthDateRequest([Required] DateOnly BirthDate);

public record ProfileDto(int Id, string Email, string UserName, DateOnly? BirthDate, bool IsSubscribed);
