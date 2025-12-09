using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Infrastructure.Persistence;

namespace TalentoPlus.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly TalentoPlusDbContext _ctx;

    public EmployeeRepository(TalentoPlusDbContext ctx)
    {
        _ctx = ctx;
    }

    public Task<Employee?> GetByIdAsync(int id)
        => _ctx.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);

    public Task<Employee?> GetByDocumentAsync(string document)
        => _ctx.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.Document == document);

    public Task<Employee?> GetByEmailAsync(string email)
        => _ctx.Employees.FirstOrDefaultAsync(e => e.Email == email);

    public Task<Employee?> GetByDocumentAndEmailAsync(string document, string email)
        => _ctx.Employees.Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Document == document && e.Email == email);

    public async Task AddAsync(Employee employee)
    {
        _ctx.Employees.Add(employee);
        await _ctx.SaveChangesAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        _ctx.Employees.Update(employee);
        await _ctx.SaveChangesAsync();
    }

    public Task<int> CountAsync()
        => _ctx.Employees.CountAsync();
}