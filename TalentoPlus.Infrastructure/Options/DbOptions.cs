namespace TalentoPlus.Infrastructure.Options;

public class DbOptions
{
    public string Host { get; set; } = "localhost";
    public string Port { get; set; } = "3306";
    public string Name { get; set; } = "talentoplus";
    public string User { get; set; } = "root";
    public string Password { get; set; } = "root";
    public bool UseSsl { get; set; } = false;
}