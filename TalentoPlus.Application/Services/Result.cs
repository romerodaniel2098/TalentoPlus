namespace TalentoPlus.Application.Services
{
    public class Result
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        // Método estático para crear un resultado exitoso
        public static Result SuccessResult() => new Result { Success = true, Message = "Operación exitosa." };

        // Método estático para crear un resultado fallido con mensaje
        public static Result Failure(string message) => new Result { Success = false, Message = message };
    }
}