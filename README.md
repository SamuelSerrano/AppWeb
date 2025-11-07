# AppWeb

## Descripción
**AppWeb** es una aplicación web desarrollada en **ASP.NET Core 8** con un **CRUD completo** para gestionar contenido dinámico.  
Se implementa el **patrón Repository** y se utiliza **Inyección de Dependencias (DI)** para mantener el código limpio y escalable.  
La aplicación se conecta a **SQL Server 2022** y puede ejecutarse localmente o mediante **Docker**.

---

## Tecnologías utilizadas

- **.NET 8 / ASP.NET Core 8**
- **Entity Framework Core**
- **SQL Server 2022**
- **Docker / Docker Compose**
- **C#**
- **Razor Pages / HTML / CSS**

---

## Estructura del proyecto

AppWeb/
│
├─ Controllers/ # Controladores del CRUD
├─ Models/ # Modelos de datos
├─ Data/ # Contexto y repositorios
├─ Views/ # Vistas Razor
├─ wwwroot/ # Archivos estáticos (CSS, JS, imágenes)
├─ appsettings.json # Configuración y conexión a la DB
├─ Dockerfile # Contenerización de la app
├─ docker-compose.yml # Orquestación app + SQL Server
└─ Program.cs # Configuración y arranque

---

## Configuración de la base de datos

La aplicación utiliza **SQL Server** con la base de datos `AppWebDB`.

**appsettings.json:**

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=AppWebDB;User Id=sa;Password=PruebaTecnica!Pass123;TrustServerCertificate=True"
}
```

docker-compose.yml (sobrescribe la conexión para Docker):

`
environment:
  ConnectionStrings__DefaultConnection: "Server=sqlserver,1433;Database=AppWebDB;User Id=sa;Password=YourStrong!Pass123;TrustServerCertificate=True"
  `

# Ejecutar la aplicación localmente

1. Instalar .NET 8 SDK y SQL Server.

2. Ejecutar migraciones EF Core:
`
dotnet ef database update
`

3. Ejecutar la aplicación:
`
dotnet run
`
4. Abrir en el navegador:
`
(http://localhost:5000)
`

# Ejecutar la aplicación con Docker

1. Instalar Docker Desktop: https://www.docker.com/products/docker-desktop/

2. Desde la raíz del proyecto:
`
docker compose up -d
`
3. Verificar contenedores activos:
`
docker compose ps
`
4. Aplicar migraciones dentro del contenedor
`
docker compose exec webapp dotnet ef database update
`
5. Abrir la aplicación
`
http://localhost:8080
`

