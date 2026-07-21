using System.Net;
using System.Net.Mail;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Services;

public class SmtpEmailService : IEmailService
{
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 587;

    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public Task SendTicketCreatedEmailAsync(Ticket ticket, string trackingLink)
    {
        return SendAsync(
            ticket.Email,
            "We've received your support ticket",
            $"Thanks {ticket.Name}, we've received your ticket. Track its status here: {trackingLink}");
    }

    public Task SendStatusChangedEmailAsync(Ticket ticket)
    {
        return SendAsync(
            ticket.Email,
            "Your support ticket status has changed",
            $"Hi {ticket.Name}, your ticket status is now '{ticket.Status}'.");
    }

    public Task SendResolutionChangedEmailAsync(Ticket ticket)
    {
        return SendAsync(
            ticket.Email,
            "There's an update on your support ticket",
            $"Hi {ticket.Name}, here's the latest update: {ticket.Resolution}");
    }

    private async Task SendAsync(string toAddress, string subject, string body)
    {
        var senderEmail = _configuration["Gmail:SenderEmail"];
        var appPassword = _configuration["Gmail:AppPassword"];

        if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(appPassword))
        {
            _logger.LogWarning("Gmail:SenderEmail or Gmail:AppPassword is not configured; skipping email send.");
            return;
        }

        try
        {
            using var client = new SmtpClient(SmtpHost, SmtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(senderEmail, appPassword),
            };

            using var message = new MailMessage(senderEmail, toAddress, subject, body);

            await client.SendMailAsync(message);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send email via Gmail SMTP.");
        }
    }
}
