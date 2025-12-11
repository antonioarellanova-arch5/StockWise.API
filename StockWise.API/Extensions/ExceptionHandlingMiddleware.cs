using Microsoft.AspNetCore.Mvc;
using StockWise.Application.Exceptions;
using System.Net;

namespace StockWise.API.Extensions
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                // Intenta ejecutar el resto del pipeline (Controladores, Servicios, etc.)
                await _next(context);
            }
            catch (Exception ex)
            {
                // Si ocurre una excepción, la atrapamos y la manejamos
                _logger.LogError(ex, "Ha ocurrido una excepción no controlada.");

                // Mapeamos la excepción a una respuesta HTTP
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // 1. Asignar el código de estado por defecto (500 Internal Server Error)
            var statusCode = HttpStatusCode.InternalServerError;
            var title = "An internal server error occurred.";
            string type = "https://tools.ietf.org/html/rfc7231#section-6.6.1"; // 500 error type
            string detail = exception.Message;

            // 2. Mapear excepciones específicas
            if (exception is NotFoundException)
            {
                statusCode = HttpStatusCode.NotFound; // 404
                title = "Resource Not Found";
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.4";
            }
            else if (exception is ConflictException)
            {
                statusCode = HttpStatusCode.Conflict; // 409
                title = "Conflict or Resource Duplication";
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.8";
            }
            else if (exception is ValidationException)
            {
                statusCode = HttpStatusCode.BadRequest; // 400
                title = "Business Rule Validation Failed";
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.1";
                // NOTA: Si necesitas devolver los Errors del ValidationException,
                // tendrías que serializar un objeto ProblemDetails más complejo que incluya la propiedad "Errors".
            }

            // 3. Configurar la respuesta
            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = (int)statusCode;

            // 4. Crear el objeto ApiError
            var error = new ApiError
            {
                Type = type,
                Title = title,
                Status = (int)statusCode,
                Detail = detail
            };

            // 5. Serializar y escribir la respuesta
            //return context.Response.WriteAsJsonAsync(problemDetails);
            return context.Response.WriteAsJsonAsync(error);

        }

    }

    internal class ApiError
    {
        /// <summary>
        /// URL que identifica el tipo de error (siguiendo el RFC 7807).
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Título breve del tipo de error (ej. "Resource Not Found").
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Código de estado HTTP de la respuesta de error (400, 404, 500).
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// Detalle específico de la instancia del error (ej. "La entidad 'Product' (5) no fue encontrada.").
        /// </summary>
        public string Detail { get; set; }
    }
}
