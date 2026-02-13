# StockWise - Backend (API) ⚙️

API REST robusta y escalable para el sistema de gestión de inventario StockWise. Construida con tecnologías modernas de Microsoft para garantizar rendimiento y seguridad.

## 🚀 Tecnologías y Herramientas

* **Framework:** .NET 8 (C#)
* **ORM:** Entity Framework Core (Code-First)
* **Base de Datos:** SQL Server
* **Seguridad:** Autenticación JWT (JSON Web Tokens)
* **Arquitectura:** Patrón de transferencia de datos con DTOs

## 🔑 Configuración y Seguridad

Por motivos de seguridad, el proyecto utiliza **User Secrets** para la gestión de credenciales en el entorno de desarrollo.

Para ejecutar el proyecto localmente:
1. Asegúrate de tener instalado el SDK de .NET 8.
2. Configura tu cadena de conexión en los secretos de usuario o en `appsettings.Development.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=TU_SERVIDOR;Database=StockWise;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
