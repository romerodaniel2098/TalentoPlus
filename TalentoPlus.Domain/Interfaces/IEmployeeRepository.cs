using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee?> GetByDocumentAsync(string document);
    Task<Employee?> GetByEmailAsync(string email);
    Task<Employee?> GetByDocumentAndEmailAsync(string document, string email);

    Task AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);

    Task<int> CountAsync();
}