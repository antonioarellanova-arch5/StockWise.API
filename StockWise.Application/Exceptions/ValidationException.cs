using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockWise.Application.Exceptions
{
    /// <summary>
    /// Excepción utilizada para errores de reglas de negocio o validación compleja.
    /// Se mapea típicamente a un 400 Bad Request (distinto del ModelState inicial).
    /// </summary>
    public class ValidationException : Exception
    {
        // Propiedad para almacenar errores detallados (útil para mapeo)
        public IDictionary<string, string[]> Errors { get; }

        public ValidationException(string message)
            : base(message)
        {
            // Inicializa la lista de errores para que no sea null
            Errors = new Dictionary<string, string[]>();
        }

        // Constructor para errores específicos de una propiedad
        public ValidationException(string propertyName, string propertyError)
            : this($"Fallo de validación en el campo '{propertyName}'.")
        {
            Errors = new Dictionary<string, string[]>
            {
                { propertyName, new string[] { propertyError } }
            };
        }
    }
}

