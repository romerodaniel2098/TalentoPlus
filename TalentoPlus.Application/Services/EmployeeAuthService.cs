using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Enums;
using TalentoPlus.Domain.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;
using OfficeOpenXml;

namespace TalentoPlus.Application.Services
{
    public class EmployeeAuthService : IEmployeeAuthService
    {
        private readonly IEmployeeRepository _employees;
        private readonly IDepartmentRepository _departments;
        private readonly IJwtService _jwt;
        private readonly IEmailService _email;

        public EmployeeAuthService(
            IEmployeeRepository employees,
            IDepartmentRepository departments,
            IJwtService jwt,
            IEmailService email)
        {
            _employees = employees;
            _departments = departments;
            _jwt = jwt;
            _email = email;
        }

        // Implementación de RegisterAsync
        public async Task RegisterAsync(RegisterEmployeeRequest request)
        {
            var existingDoc = await _employees.GetByDocumentAsync(request.Document);
            if (existingDoc is not null)
                throw new InvalidOperationException("Ya existe un empleado con ese documento.");

            var existingEmail = await _employees.GetByEmailAsync(request.Email);
            if (existingEmail is not null)
                throw new InvalidOperationException("Ya existe un empleado con ese email.");

            var dept = await _departments.GetByIdAsync(request.DepartmentId);
            if (dept is null)
                throw new InvalidOperationException("Departamento inválido.");

            // parse enums básicos
            var status = Enum.TryParse<EmployeeStatus>(request.Status, true, out var st)
                ? st : EmployeeStatus.Activo;

            var edu = Enum.TryParse<EducationLevel>(request.EducationLevel, true, out var ed)
                ? ed : EducationLevel.Profesional;

            var employee = new Employee
            {
                Document = request.Document,
                FirstName = request.FirstName,
                LastName = request.LastName,
                BirthDate = request.BirthDate,
                Address = request.Address,
                Phone = request.Phone,
                Email = request.Email,
                Position = request.Position,
                Salary = request.Salary,
                HireDate = request.HireDate,
                Status = status,
                EducationLevel = edu,
                ProfessionalProfile = request.ProfessionalProfile,
                DepartmentId = dept.Id
            };

            await _employees.AddAsync(employee);

            var fullName = $"{employee.FirstName} {employee.LastName}";
            await _email.SendWelcomeAsync(employee.Email, fullName);
        }

        // Implementación de LoginAsync
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var employee = await _employees.GetByDocumentAndEmailAsync(request.Document, request.Email);
            if (employee is null)
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            var token = _jwt.CreateToken(employee);
            return new LoginResponse(token);
        }

        // Implementación de GetMeAsync
        public async Task<EmployeeMeDto> GetMeAsync(string document)
        {
            var employee = await _employees.GetByDocumentAsync(document);
            if (employee is null)
                throw new InvalidOperationException("Empleado no encontrado.");

            var dept = employee.Department?.Name ?? "";

            return new EmployeeMeDto
            {
                Document = employee.Document,
                FullName = $"{employee.FirstName} {employee.LastName}",
                Email = employee.Email,
                Phone = employee.Phone,
                Address = employee.Address,
                Position = employee.Position,
                Salary = employee.Salary,
                HireDate = employee.HireDate,
                Status = employee.Status.ToString(),
                EducationLevel = employee.EducationLevel.ToString(),
                ProfessionalProfile = employee.ProfessionalProfile,
                Department = dept
            };
        }

        // Implementación de ImportEmployeesFromExcelAsync
        public async Task<Result> ImportEmployeesFromExcelAsync(Stream excelStream)
        {
            try
            {
                using (var package = new ExcelPackage(excelStream))
                {
                    var worksheet = package.Workbook.Worksheets[0]; // Leer la primera hoja
                    var rowCount = worksheet.Dimension.Rows; // Contar las filas

                    for (int row = 2; row <= rowCount; row++) // Comenzamos desde la fila 2 para evitar la cabecera
                    {
                        // Extraer datos del Excel
                        var document = worksheet.Cells[row, 1].Text;
                        var firstName = worksheet.Cells[row, 2].Text;
                        var lastName = worksheet.Cells[row, 3].Text;
                        var email = worksheet.Cells[row, 4].Text;
                        var departmentId = int.Parse(worksheet.Cells[row, 5].Text);
                        var status = Enum.Parse<EmployeeStatus>(worksheet.Cells[row, 6].Text);
                        var educationLevel = Enum.Parse<EducationLevel>(worksheet.Cells[row, 7].Text);

                        // Obtener el departamento
                        var department = await _departments.GetByIdAsync(departmentId);
                        if (department == null) continue; // Si el departamento no existe, ignoramos la fila

                        // Crear el empleado
                        var employee = new Employee
                        {
                            Document = document,
                            FirstName = firstName,
                            LastName = lastName,
                            Email = email,
                            Department = department,
                            Status = status,
                            EducationLevel = educationLevel
                        };

                        // Guardar el empleado en la base de datos
                        await _employees.AddAsync(employee);
                    }
                }

                return Result.SuccessResult(); // Retornar un resultado exitoso
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message); // Retornar un resultado fallido con el mensaje de error
            }
        }
    }
}
