using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Application.Interfaces;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Api.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeeAuthController : ControllerBase
    {
        private readonly IEmployeeAuthService _auth;
        private readonly IEmployeeRepository _repo;
        private readonly IPdfService _pdf;

        public EmployeeAuthController(IEmployeeAuthService auth, IEmployeeRepository repo, IPdfService pdf)
        {
            _auth = auth;
            _repo = repo;
            _pdf = pdf;
        }

        // Endpoint para registrar empleado
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterEmployeeRequest request)
        {
            try
            {
                await _auth.RegisterAsync(request);
                return Ok(new { message = "Registro exitoso. Se envió correo de bienvenida." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Endpoint para login
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var result = await _auth.LoginAsync(request);
            return Ok(result);
        }

        // Endpoint para importar empleados desde un archivo Excel
        [HttpPost("import")]
        public async Task<IActionResult> ImportEmployees([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se ha seleccionado ningún archivo.");
            }

            // Guardamos el archivo en memoria y lo procesamos
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);

                // Llamamos al servicio para procesar el archivo
                var result = await _auth.ImportEmployeesFromExcelAsync(stream);
                if (result.Success)
                {
                    return Ok(new { message = "Empleados importados exitosamente." });
                }
                return BadRequest(result.Message);
            }
        }

        // Endpoint para obtener la información de un empleado autenticado
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var document = User.Claims.FirstOrDefault(c => c.Type == "document")?.Value;
            if (string.IsNullOrWhiteSpace(document))
                return Unauthorized();

            return Ok(await _auth.GetMeAsync(document));
        }

        // Endpoint para obtener la Hoja de Vida del empleado
        [Authorize]
        [HttpGet("me/cv-pdf")]
        public async Task<IActionResult> MyCvPdf()
        {
            var document = User.Claims.FirstOrDefault(c => c.Type == "document")?.Value;
            if (string.IsNullOrWhiteSpace(document))
                return Unauthorized();

            var employee = await _repo.GetByDocumentAsync(document);
            if (employee is null)
                return NotFound();

            var bytes = _pdf.GenerateEmployeeCv(employee);
            return File(bytes, "application/pdf", $"CV_{employee.Document}.pdf");
        }
    }
}
