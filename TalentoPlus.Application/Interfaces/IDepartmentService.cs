using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Application.Interfaces;

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
}