# 🏟️ SportsIn — Backend API for a Sports Community & Coaching Platform

> **SportsIn** is a .NET backend solution designed to power a sports community platform where different user types (e.g., **Coaches** and **Institutes**) can be modeled on top of ASP.NET Core Identity, enabling a scalable foundation for future features like courses, posts, and performance analysis.

This repository showcases my backend engineering skills in **layered architecture**, **domain modeling**, and **Identity + EF Core** integration.

---

## 🧰 Tech Stack

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%209-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Identity](https://img.shields.io/badge/ASP.NET%20Identity-0B5FFF?style=for-the-badge&logo=securityscorecard&logoColor=white)

---

## ✨ Key Features (What this repo demonstrates)

### 🧱 Layered / Clean-ish Architecture (Solution-Level Separation)
The solution is organized into distinct projects to separate concerns:

- **SportsIn**: ASP.NET Core Web API (presentation layer)
- **SportsInBLL**: Business Logic Layer (application/services layer)
- **SportsInDAL**: Data Access Layer (EF Core, entities, persistence)

Even in early-stage development, this structure is a strong foundation for **Clean Architecture** principles: controllers stay thin, domain rules live in BLL, and infrastructure concerns are isolated in DAL.

### 🔐 Identity-First User Model (Extending `IdentityUser`)
The project uses **ASP.NET Core Identity** with a custom user entity:

- `AppUser : IdentityUser`
- Specialized user types like **Coach** and **Institute** inherit from `AppUser`

This demonstrates how to:
- extend Identity with domain-specific fields (e.g., `Name`, `Gender`, `Location`)
- model *user roles / profiles* as rich domain objects

### 🧩 EF Core Domain Modeling (Owned Types + Enums)
The domain model includes:

- **Owned Entity Type**: `Name` is marked with `[Owned]` to be embedded into its owner (no separate table by default)
- **Enums** for strongly-typed fields: `Gender`, `SportType`

These are practical patterns for keeping the domain expressive while maintaining clean persistence.

> ⚠️ **Note about “entire repo analysis”**: GitHub code search in chat can return a limited subset of matches/results. To review everything, browse the full repo in GitHub UI.

---

## 🏗️ Architecture & Project Structure

```text
SportsIn Solution.sln
├─ SportsIn/                # ASP.NET Core Web API (controllers, DI, middleware)
│  ├─ Controllers/
│  ├─ Program.cs
│  ├─ appsettings.json
│  └─ appsettings.Development.json
│
├─ SportsInBLL/              # Business logic (services, interfaces, DTOs)
│  ├─ Services/
│  ├─ Interfaces/
│  └─ DTOs/
│
└─ SportsInDAL/              # Persistence layer (EF Core, Identity DB context, entities)
   ├─ Data/
   │  ├─ DBContexts/
   │  ├─ Entities/
   │  └─ Configurations/
   └─ Repositories/
```

### 🔄 Request Flow (High Level)

`Controller (API)` → `BLL Services` → `DAL (DbContext/Repositories)` → `SQL Server`

---

## 🚀 Getting Started

### 1) Prerequisites

- **.NET SDK 9**
- **SQL Server** (LocalDB or full SQL Server)
- EF Core tooling (usually included with the SDK)

### 2) Clone the repository

```bash
git clone https://github.com/mohamedhanyomar2003/SportsIn-.git
cd SportsIn-
```

### 3) Configure the database connection string

This repo currently doesn’t include a `ConnectionStrings` section in `appsettings.json`.

Add one (recommended) to `SportsIn/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SportsInDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Then ensure the Web API is wired to use it (in `SportsIn/Program.cs`) by registering the DbContext:

```csharp
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

> If you don’t want to modify code, you can also place your connection string in user-secrets or environment variables, but appsettings is simplest for local dev.

### 4) Run EF Core migrations

From the repository root:

```bash
dotnet restore

# Create a migration (first time only)
dotnet ef migrations add InitialCreate \
  --project SportsInDAL \
  --startup-project SportsIn

# Apply migrations
dotnet ef database update \
  --project SportsInDAL \
  --startup-project SportsIn
```

### 5) Run the API

```bash
dotnet run --project SportsIn
```

If you’re in Development, OpenAPI is enabled and you can explore endpoints via the generated OpenAPI document.

---

## 🧪 Suggested Next Enhancements (Roadmap)

If you continue expanding this project, here are high-impact backend additions that would further showcase senior-level skills:

- ✅ **Repository + Unit of Work** implementations in `SportsInDAL/Repositories`
- ✅ **Service layer** in `SportsInBLL/Services` (auth, profiles, courses)
- ✅ **JWT authentication** (token issuing + refresh tokens)
- ✅ **Fluent API configurations** for entity relationships (in `Data/Configurations`)
- ✅ **Validation** (FluentValidation)
- ✅ **Logging** (Serilog) + structured telemetry
- ✅ **Testing** (xUnit + integration tests with Testcontainers)

---

## 👤 Author

**Mohamed Hany Omar**  
Backend Software Engineer (C# / .NET)

- GitHub: https://github.com/mohamedhanyomar2003

---

## 📄 License

If you plan to make this repository public for recruiters, consider adding a `LICENSE` (MIT is a common choice).
