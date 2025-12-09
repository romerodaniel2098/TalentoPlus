using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Infrastructure.Persistence;

namespace TalentoPlus.Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly TalentoPlusDbContext _ctx;

    public DepartmentRepository(TalentoPlusDbContext ctx)
    {
        _ctx = ctx;
    }

    public Task<List<Department>> GetAllAsync()
        => _ctx.Departments.AsNoTracking().OrderBy(d => d.Name).ToListAsync();

    public Task<Department?> GetByIdAsync(int id)
        => _ctx.Departments.FirstOrDefaultAsync(d => d.Id == id);

    public Task<Department?> GetByNameAsync(string name)
        => _ctx.Departments.FirstOrDefaultAsync(d => d.Name == name);

    public async Task AddAsync(Department department)
    {
        _ctx.Departments.Add(department);
        await _ctx.SaveChangesAsync();
    }
}