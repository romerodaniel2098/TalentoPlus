using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Application.Interfaces;

public interface IJwtService
{
    string CreateToken(Employee employee);
}   