# 📦 Inventario API — ASP.NET Core 8 + Entity Framework

REST API completa para gestión de inventario con autenticación JWT, documentación Swagger y pruebas unitarias con xUnit.

## ✨ Features
- CRUD completo de productos con paginación
- Soft delete (los registros no se borran físicamente)
- Filtro por categoría y búsqueda por texto
- Autenticación JWT con roles (Admin / User)
- Swagger UI con autenticación integrada
- Pruebas unitarias con xUnit + InMemory DB
- CORS configurado para frontend

## 🧰 Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 8 (C#) |
| ORM | Entity Framework Core 8 |
| Base de datos | SQL Server / SQLite (dev) |
| Autenticación | JWT Bearer |
| Documentación | Swagger / OpenAPI |
| Testing | xUnit, InMemory DbContext |

## 🚀 Cómo correr

### Requisitos
- .NET 8 SDK
- SQL Server (o usar SQLite en desarrollo)

```bash
# 1. Restaurar paquetes
cd src
dotnet restore

# 2. Configurar connection string en appsettings.json
# "DefaultConnection": "Server=localhost;Database=InventarioDB;Trusted_Connection=true;"

# 3. Aplicar migraciones
dotnet ef database update

# 4. Correr la API
dotnet run
# Swagger en: https://localhost:5001/swagger
```

### Correr tests
```bash
cd tests
dotnet test
```

## 📁 Estructura
```
proyecto2-dotnet-api/
├── src/
│   ├── Controllers/     # API Controllers
│   ├── Services/        # Business logic + interfaces
│   ├── Data/            # AppDbContext + configuraciones
│   ├── Models/          # Entidades
│   ├── DTOs/            # Records de entrada/salida
│   └── Program.cs       # Setup completo de la app
└── tests/
    └── ProductoServiceTests.cs
```

## 📬 Endpoints

| Method | Endpoint | Auth | Descripción |
|--------|----------|------|-------------|
| GET | /api/productos | ❌ | Listar con paginación |
| GET | /api/productos/{id} | ❌ | Obtener por ID |
| GET | /api/productos/buscar?termino= | ❌ | Buscar |
| POST | /api/productos | Admin | Crear |
| PUT | /api/productos/{id} | Admin | Actualizar |
| DELETE | /api/productos/{id} | Admin | Soft delete |

## 👨‍💻 Autor
**Cesar Alexis Camargo Godinez**  
[LinkedIn](www.linkedin.com/in/cesar-alexis-camargo-godinez-19b703269) · [GitHub](https://github.com/camargogodinezc) · [Indeed](https://profile.indeed.com/p/cesaralexisc-485lr5g) 
