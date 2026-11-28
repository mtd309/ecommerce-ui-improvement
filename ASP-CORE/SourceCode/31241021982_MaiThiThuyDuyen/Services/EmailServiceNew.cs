
using System.Net;
using System.Net.Mail;

namespace _31241021982_MaiThiThuyDuyen.Services;

public class EmailServiceNew
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailServiceNew> _logger;

    public EmailServiceNew(
        IConfiguration configuration,
        ILogger<EmailServiceNew> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> SendOrderEmailAsync(
        string customerEmail,
        string subject,
        string htmlBody)
    {
        var gmail = _configuration["Email:Address"];
        var appPassword = _configuration["Email:AppPassword"];

        if (string.IsNullOrWhiteSpace(gmail) ||
            string.IsNullOrWhiteSpace(appPassword))
        {
            _logger.LogWarning(
                "Chua cau hinh Gmail SMTP.");

            return false;
        }

        try
        {
            using var client = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential(
                    gmail, appPassword),
                Timeout = 15000
            };

            using var message = new MailMessage
            {
                From = new MailAddress(
                    gmail, "BLACKCAT ATELIER"),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            message.To.Add(customerEmail);

            await client.SendMailAsync(message);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Khong gui duoc email xac nhan don hang.");

            return false;
        }
    }
}
