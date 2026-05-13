# EventEase

Aplicación web desarrollada con Blazor Server para la gestión de eventos, registro de asistentes y seguimiento de participación.

---

# Descripción

EventEase es una aplicación construida con Blazor Web App (.NET 8/9) que permite a los usuarios:

- Navegar por eventos disponibles
- Consultar detalles de eventos
- Registrarse en eventos
- Gestionar sesiones de usuario
- Visualizar asistentes registrados
- Validar formularios
- Manejar rutas inválidas
- Implementar control de errores y buenas prácticas

El proyecto fue diseñado utilizando arquitectura basada en componentes y servicios reutilizables.

---

# Tecnologías utilizadas

- Blazor Server
- ASP.NET Core
- .NET 8 / .NET 9
- Razor Components
- Bootstrap
- Dependency Injection
- Interactive Server Rendering

---

# Funcionalidades implementadas

## Navegación de eventos

- Lista dinámica de eventos
- Tarjetas de eventos reutilizables
- Página de detalles de eventos

## Registro de usuarios

- Formulario de registro
- Validación de datos
- Validación de correo electrónico
- Prevención de registros duplicados

## Gestión de estado

- Seguimiento de sesión de usuario
- Persistencia temporal en memoria

## Rastreador de asistencia

- Registro de asistentes
- Consulta de asistentes por evento
- Contador de participación

## Manejo de errores

- Página personalizada 404
- Control de rutas inválidas
- Validaciones de formularios
- Manejo de excepciones

## Optimización y buenas prácticas

- Componentes reutilizables
- Separación de responsabilidades
- Servicios desacoplados
- Dependency Injection
- Virtualización de listas
- Logging básico

---

# Estructura del proyecto

```plaintext
EventEase/
│
├── Components/
├── Layout/
├── Models/
├── Pages/
├── Services/
├── State/
├── wwwroot/
│
├── Program.cs
├── App.razor
├── Routes.razor

Servicios implementados
EventService

Gestiona la información de los eventos.

AttendanceService

Controla los registros y asistencia de usuarios.

UserSessionService

Gestiona el estado de sesión del usuario.

Rutas principales
    /events	Lista de eventos
    /eventdetails/{id}	Detalle del evento
    /register/{id}	Registro al evento
    /attendance/{id}	Asistentes del evento
    /not-found	Página 404

Instalación
    Clonar repositorio
    git clone https://github.com/Santiago49zip/EventEase
    Entrar al proyecto
    cd EventEase
    Restaurar paquetes
    dotnet restore
    Ejecutar aplicación
    dotnet run

Mejoras futuras
    Persistencia con Entity Framework Core
    Base de datos SQL Server o SQLite
    Sistema de autenticación
    Dashboard administrativo
    Estadísticas de asistencia
    API REST
    Notificaciones
    Exportación de reportes
    Buenas prácticas aplicadas
    Clean Architecture básica
    Componentización
    Validación con DataAnnotations
    State Management
    Routing dinámico
    Manejo de errores
    Interactive Rendering
    Servicios reutilizables