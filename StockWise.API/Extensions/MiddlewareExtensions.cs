namespace StockWise.API.Extensions
{
    public static class MiddlewareExtensions
    {
        /// <summary>
        /// Extensión para registrar el Middleware de manejo de excepciones.
        /// </summary>
        public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
