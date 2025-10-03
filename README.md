Evoltis
ABM de Usuarios (con direcciones)

Este proyecto es una prueba técnica que implementa un sistema de alta, baja, modificación y consulta (ABM) de usuarios, con soporte opcional para manejar sus direcciones asociadas.

🚀 Tecnologías utilizadas
.NET 6 (Web API)
PostgreSQL como base de datos
Entity Framework Core como ORM
Docker para contenedorización
Swagger para documentación interactiva de la API
⚙️ Requisitos
Docker instalado en tu máquina
Opcional: .NET 6 SDK si querés correrlo sin Docker
PostgreSQL disponible (si no se usa Docker para la DB)
▶️ Ejecución
Opción 1: Ejecutar el proyecto directamente
Configurar la cadena de conexión en appsettings.json o en variables de entorno.
Ejecutar el proyecto con:
dotnet run --project ./NombreDelProyecto


La API quedará disponible en:
👉 https://localhost:44312

Y la documentación interactiva (Swagger) en:
👉 https://localhost:44312/swagger/index.html

Opción 2: Usar Docker

Podés levantar la aplicación dentro de un contenedor.

Construir la imagen:
docker build -t evoltis-app .

Ejecutar el contenedor (usando el archivo de configuración .dev.env):
docker run -d -p 8080:80 --env-file '.dev.env' --name myevoltis-app evoltis-app


La API quedará disponible en:
👉 http://localhost:8080

Swagger:
👉 http://localhost:8080/swagger/index.html

📂 Estructura del proyecto
Controllers/ → Endpoints de la API
Models/ → Modelos de dominio (User, Address)
Repositories/ → Implementaciones de acceso a datos (genéricas y específicas)
Services/ → Lógica de negocio
Migrations/ → Migraciones de Entity Framework Core
dockerfile → Configuración para levantar la aplicación en contenedor
📌 Endpoints principales
GET / → Lista todos los usuarios segun los filtros ingresados
POST / → Crea un nuevo usuario
PUT /{id} → Actualiza un usuario existente (y su dirección si aplica)
DELETE /{id} → Elimina un usuario y su dirección asociada
🧑‍💻 Notas
El campo Address es opcional en la edición de usuarios.
Las eliminaciones de usuarios borran también su dirección asociada.
Se puede configurar la base de datos y otras variables en .dev.env.