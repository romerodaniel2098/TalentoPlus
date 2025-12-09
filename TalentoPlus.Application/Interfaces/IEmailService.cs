namespace TalentoPlus.Application.Interfaces;

public interface IEmailService
{
    Task SendWelcomeAsync(string toEmail, string fullName);
}