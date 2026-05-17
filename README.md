# SakilaApp

SakilaApp es una aplicación web MVC basada en ASP.NET Core 10, diseñada para gestionar y visualizar datos de la base de datos de ejemplo **Sakila**. La aplicación incluye operaciones CRUD (Crear, Leer, Actualizar, Eliminar) para diversas entidades y cuenta con un sistema robusto de autenticación y autorización.

## 🚀 Características Principales

*   **Arquitectura MVC:** Implementada con ASP.NET Core MVC (Target Framework: .NET 10.0).
*   **Acceso a Datos:** Utiliza Entity Framework Core con SQL Server para la persistencia y consulta de datos (`Microsoft.EntityFrameworkCore.SqlServer`).
*   **Seguridad:** Integración completa de ASP.NET Core Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`) para:
    *   Registro e inicio de sesión de usuarios.
    *   Gestión de cuentas y recuperación de contraseñas.
    *   Protección de módulos CRUD mediante políticas de autorización.
*   **Operaciones CRUD:** Gestión completa de las principales tablas de la base de datos Sakila:
    *   🎬 Films (Películas)
    *   👥 Customers (Clientes)
    *   🏷️ Categories (Categorías)
    *   📦 Inventories (Inventarios)
    *   🏪 Stores (Tiendas)
    *   📽️ Rentals (Rentas)
*   **Interfaz de Usuario:** Vistas creadas con Razor y estilizadas para ofrecer una experiencia moderna y fluida.
*   **Manejo de Errores Silencioso:** Captura estructurada de excepciones de base de datos (ej. violaciones de claves foráneas) para proporcionar retroalimentación amigable al usuario a través del `ModelState` sin detener la aplicación.

## 🛠️ Tecnologías Utilizadas

*   **.NET 10 SDK**
*   **ASP.NET Core MVC**
*   **Entity Framework Core 10**
*   **ASP.NET Core Identity**
*   **Microsoft SQL Server**
*   **HTML5 / CSS3 / JavaScript** (Bootstrap opcional si está configurado en las vistas)

## 📋 Requisitos Previos

Antes de ejecutar este proyecto, asegúrate de tener instalado:
*   [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
*   [Microsoft SQL Server](https://www.microsoft.com/es-es/sql-server/sql-server-downloads) (o SQL Server Express / LocalDB)
*   Visual Studio 2022 o Visual Studio Code

## ⚙️ Instalación y Configuración

1.  **Clonar el repositorio:**
    ```bash
    git clone https://github.com/tu-usuario/SakilaApp.git
    cd SakilaApp
    ```

2.  **Configurar la cadena de conexión:**
    Abre el archivo `appsettings.json` o `appsettings.Development.json` y actualiza la cadena de conexión `DefaultConnection` para que apunte a tu instancia de SQL Server.

    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=TU_SERVIDOR;Database=Sakila;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
    }
    ```
    *Nota: Si aún no tienes la base de datos Sakila instalada en tu servidor, el proyecto generará las tablas si utilizas Migraciones (Code-First) o debes ejecutar un script SQL previo para cargar la BD Sakila original.*

3.  **Restaurar dependencias:**
    ```bash
    dotnet restore
    ```

4.  **Aplicar migraciones de base de datos:**
    Ejecuta el siguiente comando para crear las tablas de Identity y cualquier migración pendiente:
    ```bash
    dotnet ef database update
    ```

5.  **Ejecutar la aplicación:**
    ```bash
    dotnet run
    ```
    La aplicación se iniciará localmente (típicamente en `https://localhost:5001` o `http://localhost:5000`).

## 📁 Estructura del Proyecto

*   **`/Controllers`**: Controladores MVC que manejan la lógica de negocio (ej. `FilmsController.cs`, `InventoriesController.cs`).
*   **`/Models`**: Entidades de datos y ViewModels utilizados en las vistas.
*   **`/Views`**: Archivos Razor (`.cshtml`) que conforman la interfaz gráfica.
*   **`/Services`**: (Opcional) Lógica de negocio adicional o servicios inyectados.
*   **`/wwwroot`**: Archivos estáticos como CSS, JS e imágenes.
*   **`Program.cs`**: Configuración principal de la aplicación, inyección de dependencias y pipeline HTTP.

## 🔒 Notas sobre Seguridad y Autenticación

El sistema requiere que el usuario inicie sesión para acceder a las pantallas de mantenimiento de datos (CRUD). Las rutas sensibles están decoradas con el atributo `[Authorize]`. Asegúrate de crear un usuario a través del formulario de registro de la aplicación para comenzar a gestionar el sistema.

## 🤝 Contribución

Las contribuciones son bienvenidas. Si encuentras algún problema o deseas proponer una mejora, por favor abre un *Issue* o envía un *Pull Request*.
