namespace TalentoPlus.Application.DTOs;

public class RegisterEmployeeRequest
{
    public string Document { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateTime BirthDate { get; set; }

    public string Address { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Email { get; set; } = default!;

    public string Position { get; set; } = default!;
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }

    public string Status { get; set; } = "Activo";
    public string EducationLevel { get; set; } = "Profesional";

    public string ProfessionalProfile { get; set; } = default!;
    public int DepartmentId { get; set; }
}