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
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = HttpStatusCode.InternalServerError;
            var title = "An internal server error occurred.";
            string type = "https://tools.ietf.org/html/rfc7231#section-6.6.1";
            string detail = exception.Message;

            if (exception is NotFoundException)
            {
                statusCode = HttpStatusCode.NotFound;
                title = "Resource Not Found";
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.4";
            }
            else if (exception is ConflictException)
            {
                statusCode = HttpStatusCode.Conflict;
                title = "Conflict or Resource Duplication";
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.8";
            }
            else if (exception is ValidationException)
            {
                statusCode = HttpStatusCode.BadRequest;
                title = "Business Rule Validation Failed";
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.1";
            }

            // --- LOGGING INTELIGENTE ---

            // Obtenemos datos de la petición para que el log sea útil
            // Método HTTP (GET, POST, etc.) y ruta (ej. /api/products/5)
            var method = context.Request.Method;
            var path = context.Request.Path;

            // Si es un error 500 (Error interno), usamos LogError y guardamos el rastro (ex)
            if (statusCode == HttpStatusCode.InternalServerError)
            {
                _logger.LogError(exception,
                    "FALLO CRÍTICO: {Method} {Path} respondió 500. Detalle: {Detail}",
                    method, path, detail);
            }
            else
            {
                // Si es 400, 404, 409... usamos LogWarning. 
                // No pasamos la 'exception' completa para no ensuciar el log con el rastro de código (stack trace)
                _logger.LogWarning("AVISO DE API: {Method} {Path} respondió {StatusCode}. Motivo: {Detail}",
                    method, path, (int)statusCode, detail);
            }

            // --- Configuración de la respuesta final ---
            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = (int)statusCode;

            var error = new ApiError
            {
                Type = type,
                Title = title,
                Status = (int)statusCode,
                Detail = detail
            };

            await context.Response.WriteAsJsonAsync(error);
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
