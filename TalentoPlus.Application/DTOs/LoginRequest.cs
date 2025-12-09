namespace TalentoPlus.Application.DTOs;

public class LoginRequest
{
    public string Document { get; set; } = default!;
    public string Email { get; set; } = default!;
}