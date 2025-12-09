namespace TalentoPlus.Application.DTOs;

public class EmployeeMeDto
{
    public string Document { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Address { get; set; } = default!;
    public string Position { get; set; } = default!;
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }

    public string Status { get; set; } = default!;
    public string EducationLevel { get; set; } = default!;
    public string ProfessionalProfile { get; set; } = default!;
    public string Department { get; set; } = default!;
}