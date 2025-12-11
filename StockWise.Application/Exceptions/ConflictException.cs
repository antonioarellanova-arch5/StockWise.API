namespace StockWise.Application.Exceptions
{
    /// <summary>
    /// Excepción utilizada cuando una operación falla debido a un conflicto con el estado
    /// actual del recurso (ej: clave única duplicada). Se mapea a 409 Conflict.
    /// </summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message)
            : base(message)
        {
        }

        public ConflictException(string resourceName, object key)
            : base($"Ya existe un recurso '{resourceName}' con la clave '{key}'.")
        {
        }
    }
}