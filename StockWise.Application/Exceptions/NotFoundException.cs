namespace StockWise.Application.Exceptions
{

    /// <summary>
    /// Excepción personalizada utilizada cuando una entidad no se encuentra en la base de datos.
    /// Hereda de Exception.
    /// </summary>
    public class NotFoundException : Exception
    {
        // Constructor que llama al constructor de la base (Exception) con un mensaje.
        public NotFoundException(string name, object key)
            : base($"La entidad \"{name}\" ({key}) no fue encontrada.")
        {
            // El mensaje de error se guarda en la propiedad 'Message' de la clase base Exception.
        }

        // Constructor por defecto (opcional)
        public NotFoundException() : base() { }

        // Constructor para mensajes personalizados (opcional)
        public NotFoundException(string message) : base(message) { }

        // Constructor para envolver otra excepción (opcional)
        public NotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }
}

