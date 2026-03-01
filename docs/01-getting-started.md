# 1. Getting Started

[Back to README](../README.md) | [Next: Architecture Overview](02-architecture.md)

---

## Prerequisites

Before you can run this project, you need the following installed on your machine:

| Tool | What It Is | Download |
|------|-----------|----------|
| **.NET SDK 10+** | The development kit to build and run .NET applications | [dot.net](https://dot.net) |
| **SQL Server Express** | A free, lightweight edition of Microsoft SQL Server | [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) |
| **A code editor** | VS Code, Visual Studio, or Rider | Your choice |

### Verify .NET is installed

```bash
dotnet --version
# Should output something like: 10.0.xxx
```

### Verify SQL Server Express is running

On Windows, open **Services** (Win + R, type `services.msc`) and look for **SQL Server (SQLEXPRESS)**. It should say **Running**.

---

## How This Project Was Created

Here is exactly how this project was scaffolded from scratch. Understanding this helps you create your own projects in the future.

### Step 1: Create the Razor Pages project

```bash
dotnet new webapp -n RazorExample -o .
```

This command does the following:

```mermaid
graph TD
    A[dotnet new webapp] --> B[Creates Program.cs<br/>Entry point]
    A --> C[Creates Pages/<br/>Razor pages folder]
    A --> D[Creates wwwroot/<br/>Static files]
    A --> E[Creates .csproj<br/>Project config]
    A --> F[Creates appsettings.json<br/>App configuration]
    C --> G[Index.cshtml - Home page]
    C --> H[Shared/_Layout.cshtml - Master layout]
    C --> I[Error.cshtml - Error page]
```

> **What is `webapp`?** It's a template. .NET has many templates (`console`, `webapi`, `mvc`, `blazor`, etc.). The `webapp` template gives us a Razor Pages project with Bootstrap already wired up.

### Step 2: Add Entity Framework Core packages

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

| Package | Purpose |
|---------|---------|
| `EntityFrameworkCore.SqlServer` | The EF Core provider that knows how to talk to SQL Server |
| `EntityFrameworkCore.Tools` | Enables the `dotnet ef` CLI commands (migrations, database updates) |

These get added to your `.csproj` file as `<PackageReference>` entries — similar to how `npm install` adds to `package.json` in JavaScript.

### Step 3: Create the Model

We created `Models/Dog.cs` — a plain C# class that represents a row in the database. See [03-model-and-database.md](03-model-and-database.md) for full details.

### Step 4: Create the DbContext

We created `Data/AppDbContext.cs` — this is the bridge between your C# code and the database. See [03-model-and-database.md](03-model-and-database.md).

### Step 5: Configure the connection string

In `appsettings.json`, we added:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=RazorExampleDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Breaking this down:

| Part | Meaning |
|------|---------|
| `Server=.\SQLEXPRESS` | Connect to SQL Express on the local machine (`.` = localhost) |
| `Database=RazorExampleDb` | The database name (EF will create it if it doesn't exist) |
| `Trusted_Connection=True` | Use Windows Authentication (your Windows login) instead of a SQL password |
| `TrustServerCertificate=True` | Skip SSL certificate validation (fine for local dev) |

### Step 6: Register EF Core in Program.cs

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

This tells ASP.NET Core's **Dependency Injection** system: "whenever someone asks for an `AppDbContext`, create one connected to our SQL Server."

### Step 7: Create the migration

```bash
dotnet ef migrations add InitialCreate
```

This generates a C# file in `Migrations/` that contains the SQL instructions to create the `Dogs` table.

### Step 8: Apply the migration

```bash
dotnet ef database update
```

This actually runs the migration against SQL Server — creating the `RazorExampleDb` database and the `Dogs` table.

```mermaid
sequenceDiagram
    participant Dev as Developer
    participant CLI as dotnet ef
    participant Code as Migration C# File
    participant DB as SQL Server Express

    Dev->>CLI: dotnet ef migrations add InitialCreate
    CLI->>Code: Generates migration file<br/>with CreateTable instructions

    Dev->>CLI: dotnet ef database update
    CLI->>Code: Reads pending migrations
    CLI->>DB: CREATE DATABASE RazorExampleDb
    CLI->>DB: CREATE TABLE Dogs (...)
    CLI->>DB: INSERT INTO __EFMigrationsHistory
    DB-->>CLI: Done
    CLI-->>Dev: Database is up to date
```

### Step 9: Create the CRUD pages

We manually created 5 Razor Pages under `Pages/Dogs/`. See [05-crud-operations.md](05-crud-operations.md) for a full walkthrough.

---

## Running the Application

```bash
dotnet run
```

The console will output something like:

```
info: Now listening on: http://localhost:5110
```

Open that URL in your browser. Click **Dogs** in the navigation bar to start using the CRUD pages.

---

[Back to README](../README.md) | [Next: Architecture Overview](02-architecture.md)
