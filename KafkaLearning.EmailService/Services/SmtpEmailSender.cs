using KafkaLearning.Application.Interfaces;
using System.Net;
using System.Net.Mail;

namespace KafkaLearning.EmailService.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(
        IConfiguration configuration,
        ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(
        string to,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        var smtpServer = _configuration["EmailSettings:SmtpServer"];
        var smtpPort = _configuration.GetValue<int>("EmailSettings:SmtpPort");
        var senderEmail = _configuration["EmailSettings:SenderEmail"];
        var senderPassword = _configuration["EmailSettings:SenderPassword"];

        if (string.IsNullOrWhiteSpace(smtpServer) ||
            string.IsNullOrWhiteSpace(senderEmail) ||
            string.IsNullOrWhiteSpace(senderPassword))
        {
            throw new InvalidOperationException(
                "SMTP configuration is incomplete.");
        }

        using var message = new MailMessage(
            senderEmail,
            to,
            subject,
            body);

        using var client = new SmtpClient(smtpServer, smtpPort)
        {
            Credentials = new NetworkCredential(
                senderEmail,
                senderPassword),

            EnableSsl = true
        };

        cancellationToken.ThrowIfCancellationRequested();

        await client.SendMailAsync(message, cancellationToken);

        _logger.LogInformation(
            "Email sent successfully to {Recipient}",
            to);
    }
}