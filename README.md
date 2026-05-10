# 🚀 WebApi — ASP.NET Core .NET 10 Starter

> A clean, production-ready **ASP.NET Core Web API** built on **.NET 10**, featuring EF Core, ASP.NET Identity, JWT authentication, repository pattern, and Mapster mappings. Designed as an educational reference and a real-world starter template.

---

## ✨ Features

| Feature | Details |
|---|---|
| 🔐 Authentication | JWT-based auth via ASP.NET Identity |
| 🗄️ Database | Entity Framework Core with SQL Server |
| 🏗️ Architecture | Repository Pattern + DTOs |
| 🔄 Mapping | Mapster for fast object mapping |
| 📖 API Docs | Swagger / Swashbuckle UI |
| ⚙️ Migrations | Auto-applied on startup via `Database.Migrate()` |
| 🛡️ Error Handling | Global exception filter |

---

## 🛠️ Tech Stack

- [.NET 10](https://dotnet.microsoft.com/)
- [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [Mapster](https://github.com/MapsterMapper/Mapster)
- [Swashbuckle (Swagger)](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- SQL Server / SQL Express

---

## 📁 Project Structure

```
WebApi/
├── Controllers/          # API endpoints
│   ├── AccountController.cs      # Registration & Login (JWT)
│   ├── DepartmentController.cs   # Department CRUD
│   └── StudentController.cs      # Student CRUD
├── Models/               # EF Core entities
│   ├── ApplicationUser.cs
│   ├── Department.cs
│   └── Student.cs
├── DTOs/                 # Request / Response Data Transfer Objects
├── Repositry/            # Repository interfaces & implementations
├── Context/              # ApiContext (DbContext) + Migrations
├── Configuration/        # Mapster & app configuration
├── Filters/              # Global exception filter
├── Middleware/           # Custom pipeline middleware
└── Program.cs            # App startup & DI registrations
```

---

## ⚡ Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Express (local or remote)
- *(Optional)* `dotnet-ef` tool for manual migrations:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### 1. Clone & Restore

```bash
git clone https://github.com/YOUR_USERNAME/WebApi.git
cd WebApi
dotnet restore
```

### 2. Configure

Edit `appsettings.json` (or use environment variables / user-secrets):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=ApiDB;Trusted_Connection=True;Encrypt=False;"
  },
  "Jwt": {
    "ValidAudience": "http://localhost:5159",
    "ValidIssuer": "http://localhost:5159",
    "Secret": "<REPLACE_WITH_SECURE_VALUE>"
  }
}
```

> ⚠️ **Never commit real secrets.** Use `dotnet user-secrets` for local dev or environment variables in CI/CD.

Store JWT secret locally:
```bash
dotnet user-secrets set "Jwt:Secret" "your-very-strong-secret"
```

### 3. Run

```bash
dotnet run
```

The app will **auto-apply EF migrations** on startup.
Swagger UI is available at **`http://localhost:5159/swagger`** in Development mode.

---

## 🔌 API Overview

### Account — `/api/account`
| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/register` | Register a new user |
| `POST` | `/login` | Login and receive JWT token |

### Departments — `/api/departments`
| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/` | Get all departments |
| `GET` | `/{id}` | Get department by ID |
| `POST` | `/` | Create department |
| `PUT` | `/{id}` | Update department |
| `DELETE` | `/{id}` | Delete department |

### Students — `/api/students`
| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/` | Get all students |
| `GET` | `/{id}` | Get student by ID |
| `POST` | `/` | Create student |
| `PUT` | `/{id}` | Update student |
| `DELETE` | `/{id}` | Delete student |

> 💡 Explore all routes interactively via **Swagger UI** at `/swagger`.

---

## 🔐 Authentication Flow

1. **Register** a user via `POST /api/account/register`
2. **Login** via `POST /api/account/login` — returns a **JWT token**
3. Include the token in subsequent requests:
   ```
   Authorization: Bearer <your-token>
   ```

---

## ⚙️ Environment Variables (Production / CI-CD)

| Variable | Description |
|---|---|
| `ConnectionStrings__DefaultConnection` | Database connection string |
| `JWT__ValidAudience` | JWT audience |
| `JWT__ValidIssuer` | JWT issuer |
| `JWT__Secret` | JWT signing secret (**keep private!**) |

---

## 🤝 Contributing

Contributions are welcome!

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/my-feature`
3. Commit your changes: `git commit -m 'Add my feature'`
4. Push to the branch: `git push origin feature/my-feature`
5. Open a Pull Request

Please include reproduction steps in bug reports and a clear description of new features.

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).

---

<p align="center">Built with ❤️ using ASP.NET Core .NET 10</p>
