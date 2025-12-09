using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure.Pdf;

public class QuestPdfService : IPdfService
{
    public byte[] GenerateEmployeeCv(Employee e)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var dept = e.Department?.Name ?? "";

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header().Text("Hoja de Vida - TalentoPlus").SemiBold().FontSize(18);

                page.Content().Column(col =>
                {
                    col.Spacing(8);

                    col.Item().Text($"Nombre: {e.FirstName} {e.LastName}");
                    col.Item().Text($"Documento: {e.Document}");
                    col.Item().Text($"Email: {e.Email}");
                    col.Item().Text($"Teléfono: {e.Phone}");
                    col.Item().Text($"Dirección: {e.Address}");

                    col.Item().LineHorizontal(1);

                    col.Item().Text($"Cargo: {e.Position}");
                    col.Item().Text($"Salario: {e.Salary:C}");
                    col.Item().Text($"Fecha de ingreso: {e.HireDate:yyyy-MM-dd}");
                    col.Item().Text($"Estado: {e.Status}");
                    col.Item().Text($"Departamento: {dept}");

                    col.Item().LineHorizontal(1);

                    col.Item().Text($"Nivel educativo: {e.EducationLevel}");
                    col.Item().Text("Perfil profesional:");
                    col.Item().Text(e.ProfessionalProfile).FontSize(10).FontColor(Colors.Grey.Darken2);
                });
            });
        }).GeneratePdf();
    }
}