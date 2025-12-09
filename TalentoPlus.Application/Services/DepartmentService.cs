using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repo;

    public DepartmentService(IDepartmentRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        var items = await _repo.GetAllAsync();
        return items.Select(d => new DepartmentDto(d.Id, d.Name)).ToList();
    }
}