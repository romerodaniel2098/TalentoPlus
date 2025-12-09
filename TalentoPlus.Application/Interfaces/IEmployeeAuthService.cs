using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Services;

namespace TalentoPlus.Application.Interfaces
{
    public interface IEmployeeAuthService
    {
        Task RegisterAsync(RegisterEmployeeRequest request);
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<EmployeeMeDto> GetMeAsync(string document);
        Task<Result> ImportEmployeesFromExcelAsync(Stream excelStream); // Agregar este método
    }
}