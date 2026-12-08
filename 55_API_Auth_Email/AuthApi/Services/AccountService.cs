using System.Net;
using System.Security.Cryptography;
using System.Text;
using AuthApi.Data;
using AuthApi.Dtos;
using AuthApi.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Services;

public interface IAccountService
{
    Task ChangePasswordAsync(int userId, ChangePasswordRequest request);
    Task ForgotPasswordAsync(string email);
    Task ResetPasswordAsync(ResetPasswordRequest request);
    Task RequestEmailChangeAsync(int userId, ChangeEmailRequest request);
    Task<string> ConfirmEmailChangeAsync(string token);
}

public class AccountService(
    AppDbContext db,
    IPasswordHasher<User> hasher,
    IEmailSender email,
    IConfiguration configuration,
    ILogger<AccountService> logger) : IAccountService
{
    private static readonly TimeSpan ResetLifetime = TimeSpan.FromHours(1);
    private static readonly TimeSpan EmailChangeLifetime = TimeSpan.FromHours(24);

    private string BaseUrl => (configuration["App:BaseUrl"] ?? "http://localhost:5091").TrimEnd('/');

    // 1. Зміна пароля авторизованим користувачем (потрібен поточний пароль)
    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request)
    {
        var user = await db.Users.FindAsync(userId) ?? throw new NotFoundException("Користувача не знайдено");
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword) == PasswordVerificationResult.Failed)
            throw new BadRequestException("Поточний пароль невірний");
        if (request.CurrentPassword == request.NewPassword)
            throw new BadRequestException("Новий пароль має відрізнятися від поточного");

        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
        await db.SaveChangesAsync();
    }

    // 2. Забули пароль: генеруємо токен і надсилаємо лист з кнопкою.
    // Відповідь завжди однакова, щоб не можна було перевірити, які email зареєстровані.
    public async Task ForgotPasswordAsync(string emailAddress)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == emailAddress.Trim().ToLower());
        if (user == null)
        {
            logger.LogInformation("Запит на скидання пароля для невідомого email {Email}", emailAddress);
            return;
        }

        string token = await CreateTokenAsync(user.Id, TokenPurpose.PasswordReset, ResetLifetime);
        string link = $"{BaseUrl}/account/reset-password?token={Uri.EscapeDataString(token)}";

        await email.SendAsync(user.Email, "Скидання пароля", EmailTemplate(
            $"Вітаємо, {WebUtility.HtmlEncode(user.UserName)}!",
            "Ми отримали запит на скидання пароля. Натисніть кнопку нижче, щоб задати новий пароль. Посилання дійсне 1 годину.",
            link, "Змінити пароль",
            "Якщо ви не надсилали запит — просто проігноруйте цей лист."));
    }

    // 2. Встановлення нового пароля за токеном з листа
    public async Task ResetPasswordAsync(ResetPasswordRequest request)
    {
        var token = await FindActiveTokenAsync(request.Token, TokenPurpose.PasswordReset)
                    ?? throw new BadRequestException("Посилання недійсне або термін його дії минув");

        token.User.PasswordHash = hasher.HashPassword(token.User, request.NewPassword);
        token.UsedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    // 3. Зміна email: лист з підтвердженням надсилається на НОВУ пошту.
    // Email змінюється тільки після переходу за посиланням.
    public async Task RequestEmailChangeAsync(int userId, ChangeEmailRequest request)
    {
        var user = await db.Users.FindAsync(userId) ?? throw new NotFoundException("Користувача не знайдено");
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            throw new BadRequestException("Пароль невірний");

        string newEmail = request.NewEmail.Trim().ToLowerInvariant();
        if (newEmail == user.Email) throw new BadRequestException("Це ваша поточна пошта");
        if (await db.Users.AnyAsync(u => u.Email == newEmail)) throw new ConflictException("Ця пошта вже використовується");

        string token = await CreateTokenAsync(user.Id, TokenPurpose.EmailChange, EmailChangeLifetime, newEmail);
        string link = $"{BaseUrl}/api/account/confirm-email-change?token={Uri.EscapeDataString(token)}";

        await email.SendAsync(newEmail, "Підтвердження нової пошти", EmailTemplate(
            $"Вітаємо, {WebUtility.HtmlEncode(user.UserName)}!",
            $"Ви хочете змінити email облікового запису з {WebUtility.HtmlEncode(user.Email)} на цю адресу. Натисніть кнопку, щоб підтвердити. Посилання дійсне 24 години.",
            link, "Підтвердити email",
            "Якщо це були не ви — нічого не робіть, пошта не зміниться."));
    }

    public async Task<string> ConfirmEmailChangeAsync(string tokenValue)
    {
        var token = await FindActiveTokenAsync(tokenValue, TokenPurpose.EmailChange)
                    ?? throw new BadRequestException("Посилання недійсне або термін його дії минув");

        string newEmail = token.NewEmail!;
        if (await db.Users.AnyAsync(u => u.Email == newEmail && u.Id != token.UserId))
            throw new ConflictException("Ця пошта вже використовується");

        token.User.Email = newEmail;
        token.UsedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return newEmail;
    }

    private async Task<string> CreateTokenAsync(int userId, TokenPurpose purpose, TimeSpan lifetime, string? newEmail = null)
    {
        // попередні невикористані токени цього типу стають недійсними
        var old = await db.UserTokens.Where(t => t.UserId == userId && t.Purpose == purpose && t.UsedAt == null).ToListAsync();
        old.ForEach(t => t.UsedAt = DateTime.UtcNow);

        string token = Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        db.UserTokens.Add(new UserToken
        {
            UserId = userId,
            Purpose = purpose,
            TokenHash = Hash(token),
            NewEmail = newEmail,
            ExpiresAt = DateTime.UtcNow.Add(lifetime)
        });
        await db.SaveChangesAsync();
        return token;
    }

    private async Task<UserToken?> FindActiveTokenAsync(string token, TokenPurpose purpose)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        string hash = Hash(token.Trim());
        var found = await db.UserTokens.Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash && t.Purpose == purpose);
        return found is { IsActive: true } ? found : null;
    }

    private static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static string EmailTemplate(string greeting, string text, string link, string button, string footer) => $"""
        <div style="font-family:Arial,sans-serif;max-width:520px;margin:auto;padding:24px;border:1px solid #e5e7eb;border-radius:12px">
          <h2 style="color:#1e3a8a">{greeting}</h2>
          <p style="font-size:15px;line-height:1.5">{text}</p>
          <p style="text-align:center;margin:28px 0">
            <a href="{link}" style="background:#2563eb;color:#fff;padding:12px 24px;border-radius:8px;text-decoration:none;font-weight:bold">{button}</a>
          </p>
          <p style="font-size:12px;color:#6b7280">Якщо кнопка не працює, скопіюйте посилання: {link}</p>
          <p style="font-size:12px;color:#6b7280">{footer}</p>
        </div>
        """;
}
