namespace AuthApi.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string UserName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ДЗ Quartz: дата народження та підписка на розсилку
    public DateOnly? BirthDate { get; set; }
    public bool IsSubscribed { get; set; }
    public int? LastBirthdayGreetingYear { get; set; } // щоб не привітати двічі за рік

    public ICollection<Role> Roles { get; set; } = new List<Role>();
}
