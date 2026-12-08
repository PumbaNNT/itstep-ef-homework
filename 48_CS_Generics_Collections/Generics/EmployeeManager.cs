namespace Generics;

// Завдання 4: логіни та паролі співробітників у Dictionary<string, string>
public class EmployeeManager
{
    private readonly Dictionary<string, string> _accounts = new(StringComparer.OrdinalIgnoreCase);

    public IEnumerable<string> Logins => _accounts.Keys.OrderBy(k => k);

    public void Add(string login, string password)
    {
        Validate(login, password);
        if (!_accounts.TryAdd(login, password))
            throw new ArgumentException($"Логін \"{login}\" уже існує");
    }

    public bool Remove(string login) => _accounts.Remove(login);

    public void Update(string login, string? newLogin, string? newPassword)
    {
        if (!_accounts.TryGetValue(login, out string? password))
            throw new KeyNotFoundException($"Логін \"{login}\" не знайдено");

        string finalLogin = newLogin ?? login;
        string finalPassword = newPassword ?? password;
        Validate(finalLogin, finalPassword);

        bool loginChanged = !string.Equals(finalLogin, login, StringComparison.OrdinalIgnoreCase);
        if (loginChanged && _accounts.ContainsKey(finalLogin))
            throw new ArgumentException($"Логін \"{finalLogin}\" уже зайнятий");

        _accounts.Remove(login);
        _accounts[finalLogin] = finalPassword;
    }

    public string? GetPassword(string login) => _accounts.TryGetValue(login, out string? password) ? password : null;

    private static void Validate(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login)) throw new ArgumentException("Логін не може бути порожнім");
        if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Пароль не може бути порожнім");
    }
}
