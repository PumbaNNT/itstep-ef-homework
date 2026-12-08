namespace AuthApi.Entities;

// Одноразовий токен для скидання пароля або підтвердження нової пошти.
// У базі зберігається лише SHA-256 хеш токена — навіть з доступом до БД токеном не скористатися.
public class UserToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public TokenPurpose Purpose { get; set; }
    public string TokenHash { get; set; } = "";
    public string? NewEmail { get; set; }      // для зміни email
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }

    public bool IsActive => UsedAt == null && ExpiresAt > DateTime.UtcNow;
}

public enum TokenPurpose
{
    PasswordReset = 1,
    EmailChange = 2
}
