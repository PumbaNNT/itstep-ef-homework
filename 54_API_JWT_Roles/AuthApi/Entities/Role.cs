namespace AuthApi.Entities;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string User = "User";
}
