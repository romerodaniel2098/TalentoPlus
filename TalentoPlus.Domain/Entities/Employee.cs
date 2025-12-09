using TalentoPlus.Domain.Enums;

namespace TalentoPlus.Domain.Entities;

public class Employee
{
    public int Id { get; set; }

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

    public EmployeeStatus Status { get; set; }
    public EducationLevel EducationLevel { get; set; }

    public string ProfessionalProfile { get; set; } = default!;

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
}