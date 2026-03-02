using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace StockWise.API.Filters
{
    // Usamos IActionFilter para una ejecución síncrona simple antes de la acción
    public class ValidatePositiveIdFilter : IActionFilter
    {
        private readonly ProblemDetailsFactory _problemDetailsFactory;
        // inyectamos el logger para registrar los intentos de acceso con ID no válidos
        private readonly ILogger<ValidatePositiveIdFilter> _logger;

        public ValidatePositiveIdFilter(ProblemDetailsFactory problemDetailsFactory, ILogger<ValidatePositiveIdFilter> logger)
        {
            _problemDetailsFactory = problemDetailsFactory;
            _logger = logger;
        }

        // Se ejecuta ANTES de que el método del controlador sea invocado
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // 1. Intentar obtener el parámetro 'id' de la ruta (ruta/{id})
            if (context.ActionArguments.TryGetValue("id", out var idValue) && idValue is int id)
            {
                // 2. Verificar la condición: ID debe ser positivo
                if (id <= 0)
                {
                    _logger.LogWarning("Validación fallida: El ID '{Id}' no es positivo. Ruta: {Path}",
                        id, context.HttpContext.Request.Path);

                    // 3. Crear el objeto de error (similar a tu ApiError, pero ProblemDetails es el estándar)
                    // Usamos ProblemDetailsFactory para crear un 400 estándar
                    var problemDetails = _problemDetailsFactory.CreateProblemDetails(
                        context.HttpContext,
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid Request Parameter",
                        detail: $"The provided ID '{id}' must be a positive integer."
                    );


                    // 4. Cortar el pipeline y devolver 400
                    context.Result = new ObjectResult(problemDetails)
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        ContentTypes = { "application/problem+json" }
                    };

                    // Opcional: Registrar el error
                    // Aquí podríamos usar ILogger para registrar que se bloqueó una petición inválida.
                }
            }
        }

        // Se ejecuta DESPUÉS del método del controlador (no necesitamos hacer nada aquí)
        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}

        