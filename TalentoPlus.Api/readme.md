# TalentoPlus S.A.S. - Employee Management System

## Project Overview
The **TalentoPlus Employee Management System** is a modern solution aimed at automating and centralizing employee management for the fictional company **TalentoPlus S.A.S.** The system consists of a **Web Application** (for HR administrators) and a **REST API** for managing employee data. The project utilizes **ASP.NET Core** and **MySQL** as the main technologies.

## Technologies Used
- **ASP.NET Core**: Framework for developing the web application and API.
- **MySQL**: Relational database management system.
- **ASP.NET Core Identity**: For authentication and authorization.
- **Swagger**: API documentation and testing.
- **Docker**: To containerize the application for easy deployment.
- **JWT**: JSON Web Token for securing the API endpoints.
- **C#**: Programming language for backend development.
- **EF Core**: Object-Relational Mapping (ORM) tool for database access.
- **AutoMapper**: For object-to-object mapping between entities and DTOs.

## Prerequisites
1. **.NET 6/7 SDK** or higher installed on your machine.
2. **MySQL** database running locally or remotely.
3. **Docker** (optional for containerization).
4. **Visual Studio or JetBrains Rider** (optional, for better development experience).

## Installation

### 1. Clone the repository

```bash
git clone https://github.com/romerodaniel2098/TalentoPlus.git
cd TalentoPlus
2. Set up the MySQL database
Create a new MySQL database or use an existing one.

You can modify the appsettings.json file to configure the connection string for your MySQL instance.

Example:

json
Copiar código
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=talentoplusdb;Uid=youruser;Pwd=yourpassword"
}
3. Apply migrations and update the database
In your terminal, run the following commands to apply migrations:

bash
Copiar código
dotnet ef migrations add InitialCreate -p src/TalentoPlus.Infrastructure -s src/TalentoPlus.Api
dotnet ef database update -p src/TalentoPlus.Infrastructure -s src/TalentoPlus.Api
4. Run the application
You can run the application using Visual Studio, JetBrains Rider, or the command line.

To run it via command line:

bash
Copiar código
dotnet run --project src/TalentoPlus.Api
This will start both the API and the web application.

5. Testing the API with Swagger
Once the application is running, you can access the Swagger API documentation at:

bash
Copiar código
http://localhost:5000/swagger
Use this to test API endpoints such as creating, reading, updating, and deleting employees.

6. Access the web application
If you have set up the web front-end (if applicable), you can access it at:

arduino
Copiar código
http://localhost:5001
Docker Setup (Optional)
To run the application using Docker, ensure Docker is installed and then run:

bash
Copiar código
docker-compose up
This will build and start the containers for both the API and MySQL.

Authentication
The system uses ASP.NET Core Identity for user authentication.

The default role is Admin, which has access to the HR management system.

JWT tokens are used for authentication when accessing the API endpoints.

Endpoints
Here are some key API endpoints:

GET /api/employees: List all employees.

POST /api/employees: Create a new employee.

PUT /api/employees/{id}: Update an employee by ID.

DELETE /api/employees/{id}: Delete an employee by ID.

Refer to the Swagger interface for a full list of API endpoints.

TalentoPlus S.A.S. - Sistema de Gestión de Empleados
Descripción del Proyecto
El Sistema de Gestión de Empleados TalentoPlus es una solución moderna destinada a automatizar y centralizar la gestión de empleados para la empresa ficticia TalentoPlus S.A.S. El sistema consta de una Aplicación Web (para administradores de recursos humanos) y una API REST para gestionar los datos de los empleados. El proyecto utiliza ASP.NET Core y MySQL como tecnologías principales.

Tecnologías Usadas
ASP.NET Core: Framework para desarrollar la aplicación web y la API.

MySQL: Sistema de gestión de bases de datos relacionales.

ASP.NET Core Identity: Para autenticación y autorización.

Swagger: Documentación y pruebas de la API.

Docker: Para contenerizar la aplicación y facilitar el despliegue.

JWT: JSON Web Token para asegurar los endpoints de la API.

C#: Lenguaje de programación para el desarrollo backend.

EF Core: Herramienta de mapeo objeto-relacional (ORM) para el acceso a la base de datos.

AutoMapper: Para el mapeo entre entidades y DTOs.

Requisitos Previos
Tener instalado el .NET 6/7 SDK o superior.

Tener una base de datos MySQL ejecutándose localmente o de forma remota.

Tener instalado Docker (opcional para contenerización).

Tener Visual Studio o JetBrains Rider (opcional, para una mejor experiencia de desarrollo).

Instalación
1. Clonar el repositorio
bash
Copiar código
git clone https://github.com/romerodaniel2098/TalentoPlus.git
cd TalentoPlus
2. Configurar la base de datos MySQL
Crea una nueva base de datos MySQL o usa una existente.

Modifica el archivo appsettings.json para configurar la cadena de conexión de tu instancia de MySQL.

Ejemplo:

json
Copiar código
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=talentoplusdb;Uid=tuusuario;Pwd=tucontraseña"
}
3. Aplicar las migraciones y actualizar la base de datos
En la terminal, ejecuta los siguientes comandos para aplicar las migraciones:

bash
Copiar código
dotnet ef migrations add InitialCreate -p src/TalentoPlus.Infrastructure -s src/TalentoPlus.Api
dotnet ef database update -p src/TalentoPlus.Infrastructure -s src/TalentoPlus.Api
4. Ejecutar la aplicación
Puedes ejecutar la aplicación usando Visual Studio, JetBrains Rider o la línea de comandos.

Para ejecutarla desde la línea de comandos:

bash
Copiar código
dotnet run --project src/TalentoPlus.Api
Esto iniciará tanto la API como la aplicación web.

5. Probar la API con Swagger
Una vez que la aplicación esté en ejecución, puedes acceder a la documentación de la API Swagger en:

bash
Copiar código
http://localhost:5000/swagger
Usa esta interfaz para probar los endpoints de la API, como crear, leer, actualizar y eliminar empleados.

6. Acceder a la aplicación web
Si has configurado la interfaz web (si corresponde), podrás acceder a ella en:

arduino
Copiar código
http://localhost:5001
Configuración de Docker (Opcional)
Para ejecutar la aplicación usando Docker, asegúrate de tener Docker instalado y luego ejecuta:

bash
Copiar código
docker-compose up
Esto construirá y pondrá en marcha los contenedores tanto para la API como para MySQL.

Autenticación
El sistema usa ASP.NET Core Identity para la autenticación de usuarios.

El rol predeterminado es Admin, el cual tiene acceso al sistema de gestión de recursos humanos.

Se utilizan tokens JWT para la autenticación al acceder a los endpoints de la API.

Endpoints
Aquí están algunos de los endpoints clave de la API:

GET /api/employees: Listar todos los empleados.

POST /api/employees: Crear un nuevo empleado.

PUT /api/employees/{id}: Actualizar un empleado por ID.

DELETE /api/employees/{id}: Eliminar un empleado por ID.

Consulta la interfaz de Swagger para una lista completa de los endpoints de la API.





css
Copiar código

Este archivo lo puedes guardar como `README.md` y usarlo en tu proyecto. ¡Listo para integrarlo!