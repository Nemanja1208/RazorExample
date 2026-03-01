# RazorExample - Dogs CRUD Application

A .NET Core Web Application built with **Razor Pages** and **Entity Framework Core** connected to **SQL Server Express**. This project demonstrates a complete CRUD (Create, Read, Update, Delete) workflow using a single `Dog` model.

## Quick Start

```bash
# 1. Make sure SQL Server Express is running

# 2. Restore dependencies
dotnet restore

# 3. Apply database migration
dotnet ef database update

# 4. Run the application
dotnet run
```

Then open your browser to `http://localhost:5110` (check console output for exact port).

---

## Documentation

This project includes detailed documentation written for students learning ASP.NET Core. Start here and follow the links in order:

| # | Document | What You'll Learn |
|---|----------|-------------------|
| 1 | [Getting Started](docs/01-getting-started.md) | Prerequisites, project setup, how the project was created |
| 2 | [Architecture Overview](docs/02-architecture.md) | Project structure, how all the pieces fit together, request lifecycle |
| 3 | [The Model & Database](docs/03-model-and-database.md) | The Dog model, Entity Framework Core, migrations, DbContext |
| 4 | [Razor Pages Explained](docs/04-razor-pages.md) | How Razor Pages work, the `.cshtml` + `.cshtml.cs` pattern, layouts, tag helpers |
| 5 | [CRUD Operations Walkthrough](docs/05-crud-operations.md) | Step-by-step walkthrough of every Create, Read, Update, Delete page |

---

## Tech Stack

| Technology | Purpose |
|------------|---------|
| .NET 10 | Runtime & SDK |
| ASP.NET Core Razor Pages | UI framework (server-rendered HTML) |
| Entity Framework Core 10 | ORM (Object-Relational Mapper) for database access |
| SQL Server Express | Database engine |
| Bootstrap 5 | CSS framework for styling |
| jQuery | Client-side validation support |

---

## Project Structure at a Glance

```
RazorExample/
├── Data/
│   └── AppDbContext.cs          # EF Core database context
├── Models/
│   └── Dog.cs                   # The Dog entity
├── Migrations/
│   └── *_InitialCreate.cs       # Auto-generated migration
├── Pages/
│   ├── Shared/
│   │   ├── _Layout.cshtml       # Master layout (nav, footer)
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── Dogs/
│   │   ├── Index.cshtml(.cs)    # List all dogs
│   │   ├── Create.cshtml(.cs)   # Add a new dog
│   │   ├── Edit.cshtml(.cs)     # Update a dog
│   │   ├── Details.cshtml(.cs)  # View a dog
│   │   └── Delete.cshtml(.cs)   # Delete a dog
│   ├── _ViewImports.cshtml      # Global Razor directives
│   ├── _ViewStart.cshtml        # Default layout assignment
│   ├── Index.cshtml(.cs)        # Home page
│   └── Error.cshtml(.cs)        # Error page
├── wwwroot/                     # Static files (CSS, JS, libraries)
├── Program.cs                   # Application entry point & configuration
├── appsettings.json             # Configuration (connection string)
└── RazorExample.csproj          # Project file (packages, target framework)
```

---

## High-Level Data Flow

```mermaid
graph LR
    A[Browser] -->|HTTP Request| B[ASP.NET Core Server]
    B -->|Razor Page Handler| C[PageModel C#]
    C -->|LINQ Query| D[EF Core DbContext]
    D -->|SQL| E[(SQL Server Express)]
    E -->|Data| D
    D -->|Entity Objects| C
    C -->|Model binding| F[Razor View .cshtml]
    F -->|HTML Response| A
```

---

## License

This is a teaching project. Use it freely for learning purposes.
