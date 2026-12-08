using System.Net;
using System.Net.Mail;
using System.Text;

namespace AuthApi.Services;

public class EmailOptions
{
    // "Pickup" — листи зберігаються у папку як .eml файли (зручно для розробки),
    // "Smtp" — реальна відправка через SMTP-сервер (напр. smtp.gmail.com з паролем застосунку)
    public string Mode { get; set; } = "Pickup";
    public string PickupDirectory { get; set; } = "emails";
    public string From { get; set; } = "noreply@authapi.local";
    public string FromName { get; set; } = "Auth API";
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string? UserName { get; set; }
    public string? Password { get; set; }
}

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string htmlBody);
}

public class SmtpEmailSender(Microsoft.Extensions.Options.IOptions<EmailOptions> options, ILogger<SmtpEmailSender> logger) : IEmailSender
{
    private readonly EmailOptions _options = options.Value;

    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(_options.From, _options.FromName, Encoding.UTF8),
            Subject = subject,
            SubjectEncoding = Encoding.UTF8,
            Body = htmlBody,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true
        };
        message.To.Add(to);

        using var client = new SmtpClient();
        if (_options.Mode.Equals("Smtp", StringComparison.OrdinalIgnoreCase))
        {
            client.Host = _options.Host;
            client.Port = _options.Port;
            client.EnableSsl = _options.EnableSsl;
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            if (!string.IsNullOrEmpty(_options.UserName))
                client.Credentials = new NetworkCredential(_options.UserName, _options.Password);
        }
        else
        {
            string folder = Path.GetFullPath(_options.PickupDirectory);
            Directory.CreateDirectory(folder);
            client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
            client.PickupDirectoryLocation = folder;
        }

        await client.SendMailAsync(message);
        logger.LogInformation("Лист \"{Subject}\" для {To} відправлено ({Mode})", subject, to, _options.Mode);
    }
}
