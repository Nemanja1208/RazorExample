# 2. Architecture Overview

[Back to README](../README.md) | [Previous: Getting Started](01-getting-started.md) | [Next: Model & Database](03-model-and-database.md)

---

## The Big Picture

This application follows a layered architecture. Each layer has a single responsibility:

```mermaid
graph TB
    subgraph "Browser (Client)"
        A[User sees HTML page]
    end

    subgraph "ASP.NET Core Server"
        subgraph "Presentation Layer"
            B[Razor Pages<br/>.cshtml files<br/>HTML + C# templates]
            C[PageModel<br/>.cshtml.cs files<br/>C# handler logic]
        end

        subgraph "Data Access Layer"
            D[AppDbContext<br/>EF Core DbContext]
        end

        subgraph "Domain Layer"
            E[Dog Model<br/>C# class]
        end
    end

    subgraph "Database"
        F[(SQL Server Express<br/>RazorExampleDb)]
    end

    A <-->|HTTP| B
    B <--> C
    C <--> D
    D <--> F
    E -.->|used by| C
    E -.->|mapped to table by| D
```

| Layer | Files | Responsibility |
|-------|-------|---------------|
| **Presentation** | `.cshtml` + `.cshtml.cs` | Render HTML, handle user input |
| **Data Access** | `AppDbContext.cs` | Translate C# operations to SQL queries |
| **Domain** | `Dog.cs` | Define the shape of data + validation rules |
| **Database** | SQL Server | Store and retrieve persistent data |

---

## How a Request Flows Through the Application

When a user clicks a link or submits a form, here is what happens step by step:

```mermaid
sequenceDiagram
    actor User
    participant Browser
    participant Kestrel as Kestrel Web Server
    participant Middleware as ASP.NET Middleware Pipeline
    participant Router as Razor Page Router
    participant PM as PageModel (.cshtml.cs)
    participant DB as AppDbContext
    participant SQL as SQL Server

    User->>Browser: Clicks "Dogs" link
    Browser->>Kestrel: GET /Dogs
    Kestrel->>Middleware: Pass request through pipeline

    Note over Middleware: UseRouting()<br/>UseAuthorization()<br/>MapRazorPages()

    Middleware->>Router: Match URL to Razor Page
    Router->>PM: Call OnGetAsync()
    PM->>DB: _db.Dogs.ToListAsync()
    DB->>SQL: SELECT * FROM Dogs
    SQL-->>DB: Result rows
    DB-->>PM: List of Dog objects
    PM-->>Router: Return Page()

    Note over Router: Razor engine renders<br/>.cshtml template with<br/>Model data

    Router-->>Middleware: HTML string
    Middleware-->>Kestrel: HTTP 200 + HTML
    Kestrel-->>Browser: HTML Response
    Browser-->>User: Rendered page with dogs table
```

---

## Program.cs — The Entry Point

`Program.cs` is where everything starts. It configures the application in two phases:

```mermaid
graph TD
    subgraph "Phase 1: Build (configure services)"
        A[WebApplication.CreateBuilder] --> B[Add DbContext service]
        B --> C[Add Razor Pages service]
        C --> D[builder.Build]
    end

    subgraph "Phase 2: Run (configure middleware pipeline)"
        D --> E[UseExceptionHandler]
        E --> F[UseRouting]
        F --> G[UseAuthorization]
        G --> H[MapStaticAssets]
        H --> I[MapRazorPages]
        I --> J[app.Run]
    end
```

Here's the actual code annotated:

```csharp
// PHASE 1: Configure Services (Dependency Injection container)
var builder = WebApplication.CreateBuilder(args);

// Register EF Core — "when someone needs AppDbContext, create one with this connection"
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Razor Pages — enables the Pages/ folder convention
builder.Services.AddRazorPages();

var app = builder.Build();

// PHASE 2: Configure the HTTP Pipeline (middleware runs in order, top to bottom)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");  // Show friendly error page in production
}

app.UseRouting();          // Match incoming URLs to endpoints
app.UseAuthorization();    // Check permissions (we're not using auth, but it's in the pipeline)

app.MapStaticAssets();     // Serve files from wwwroot/ (CSS, JS, images)
app.MapRazorPages()        // Map URLs to Razor Pages in the Pages/ folder
   .WithStaticAssets();

app.Run();                 // Start listening for HTTP requests
```

---

## Dependency Injection (DI)

Dependency Injection is a core concept in ASP.NET Core. Instead of creating objects yourself with `new`, you **register** them in `Program.cs` and ASP.NET **injects** them into your classes automatically.

```mermaid
graph LR
    subgraph "Program.cs (Registration)"
        A["builder.Services.AddDbContext&lt;AppDbContext&gt;(...)"]
    end

    subgraph "DI Container"
        B[AppDbContext is registered]
    end

    subgraph "PageModel Constructor (Resolution)"
        C["public IndexModel(AppDbContext db)"]
    end

    A --> B
    B -->|ASP.NET creates & injects| C
```

**Why?** DI makes your code:
- **Testable** — you can swap in a fake database for unit tests
- **Loosely coupled** — PageModels don't know *how* to create a DbContext, they just receive one
- **Configurable** — change the database connection in one place (`Program.cs`), all pages get the update

---

## URL Routing Convention

Razor Pages uses a **convention-based** routing system. The file path inside `Pages/` determines the URL:

| File Path | URL |
|-----------|-----|
| `Pages/Index.cshtml` | `/` or `/Index` |
| `Pages/Privacy.cshtml` | `/Privacy` |
| `Pages/Dogs/Index.cshtml` | `/Dogs` or `/Dogs/Index` |
| `Pages/Dogs/Create.cshtml` | `/Dogs/Create` |
| `Pages/Dogs/Edit.cshtml` | `/Dogs/Edit/3` |
| `Pages/Dogs/Details.cshtml` | `/Dogs/Details/3` |
| `Pages/Dogs/Delete.cshtml` | `/Dogs/Delete/3` |

> The `{id:int}` in the `@page` directive (e.g., `@page "{id:int}"`) adds a route parameter. The URL `/Dogs/Edit/3` passes `id = 3` to the handler method.

```mermaid
graph TD
    A["GET /Dogs/Edit/3"] --> B{Razor Page Router}
    B -->|Maps to| C["Pages/Dogs/Edit.cshtml"]
    B -->|Extracts| D["id = 3"]
    C --> E["EditModel.OnGetAsync(int id)"]
    D --> E
```

---

## The Middleware Pipeline

Every HTTP request passes through a chain of **middleware** components. Each one can inspect/modify the request, then pass it along:

```mermaid
graph LR
    A[HTTP Request] --> B[Exception Handler]
    B --> C[Routing]
    C --> D[Authorization]
    D --> E{Static File?}
    E -->|Yes| F[Serve from wwwroot/]
    E -->|No| G[Razor Page Handler]
    G --> H[HTTP Response]
    F --> H
```

Key points:
- **Order matters.** Exception handling wraps everything, so it catches errors from any later middleware.
- **Static files** (CSS, JS, images in `wwwroot/`) are served directly without hitting Razor Pages.
- **Razor Pages** is the final handler — if no static file matches, it looks for a matching `.cshtml` page.

---

## What's in wwwroot/?

The `wwwroot/` folder contains all **static assets** — files served directly to the browser without server processing:

```
wwwroot/
├── css/
│   └── site.css          # Your custom styles
├── js/
│   └── site.js           # Your custom JavaScript
└── lib/
    ├── bootstrap/        # Bootstrap CSS framework
    └── jquery/           # jQuery (used for validation)
```

Anything in `wwwroot/` is publicly accessible. For example, `wwwroot/css/site.css` is served at the URL `/css/site.css`.

---

[Back to README](../README.md) | [Previous: Getting Started](01-getting-started.md) | [Next: Model & Database](03-model-and-database.md)
