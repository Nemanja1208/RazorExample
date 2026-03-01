# 3. The Model & Database

[Back to README](../README.md) | [Previous: Architecture Overview](02-architecture.md) | [Next: Razor Pages Explained](04-razor-pages.md)

---

## What Is a Model?

A **model** is a C# class that represents a "thing" in your application. Each model typically maps to one table in the database. Each **property** of the model becomes a **column** in that table.

```mermaid
graph LR
    subgraph "C# World"
        A["Dog class<br/>────────<br/>Id: int<br/>Name: string<br/>Breed: string<br/>Age: int<br/>Notes: string?"]
    end

    subgraph "SQL Server World"
        B["Dogs table<br/>────────<br/>Id INT PK IDENTITY<br/>Name NVARCHAR(100)<br/>Breed NVARCHAR(50)<br/>Age INT<br/>Notes NVARCHAR(500) NULL"]
    end

    A <-->|"Entity Framework Core<br/>(automatic mapping)"| B
```

---

## The Dog Model

Here is the complete model with every line explained:

```csharp
using System.ComponentModel.DataAnnotations;  // Gives us validation attributes

namespace RazorExample.Models;

public class Dog
{
    public int Id { get; set; }               // Primary Key (EF detects "Id" by convention)

    [Required, MaxLength(100)]                // Must have a value, max 100 characters
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]                 // Must have a value, max 50 characters
    public string Breed { get; set; } = string.Empty;

    [Range(0, 30)]                            // Must be between 0 and 30
    public int Age { get; set; }

    [MaxLength(500)]                          // Optional field, max 500 characters
    public string? Notes { get; set; }        // The "?" means this is nullable
}
```

### Key Concepts

**Primary Key by Convention**: EF Core automatically treats a property named `Id` (or `<ClassName>Id`, e.g., `DogId`) as the primary key. No extra configuration needed.

**Data Annotations**: The attributes in square brackets (`[Required]`, `[MaxLength]`, `[Range]`) serve **two purposes**:

```mermaid
graph TD
    A["[Required, MaxLength(100)]"] --> B[Server-Side Validation<br/>ModelState.IsValid check<br/>in PageModel]
    A --> C[Database Schema<br/>NOT NULL + NVARCHAR 100<br/>in migration]
    A --> D[Client-Side Validation<br/>jQuery validation in browser<br/>via tag helpers]
```

| Attribute | Server Effect | Database Effect | Client Effect |
|-----------|--------------|-----------------|---------------|
| `[Required]` | `ModelState.IsValid` fails if empty | Column is `NOT NULL` | Field shows "required" error before submit |
| `[MaxLength(100)]` | Rejects strings over 100 chars | Column is `NVARCHAR(100)` | Input limited in browser |
| `[Range(0, 30)]` | Rejects values outside 0–30 | No effect on schema | Shows range error before submit |

**Nullable Reference Type** (`string?`): The `?` on `Notes` tells both C# and EF Core that this field is optional. In the database, it becomes a `NULL`-able column.

---

## The DbContext

The `DbContext` is the **bridge** between your C# code and the database. Think of it as a session with the database.

```csharp
using Microsoft.EntityFrameworkCore;
using RazorExample.Models;

namespace RazorExample.Data;

public class AppDbContext : DbContext
{
    // Constructor receives connection options from DI
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Each DbSet<T> maps to a database table
    public DbSet<Dog> Dogs => Set<Dog>();
}
```

### What is a DbSet?

A `DbSet<Dog>` represents the `Dogs` table. It's how you query and save data:

```mermaid
graph TD
    subgraph "Your C# Code"
        A["_db.Dogs.ToListAsync()"] -->|"translates to"| B["SELECT * FROM Dogs"]
        C["_db.Dogs.FindAsync(3)"] -->|"translates to"| D["SELECT * FROM Dogs WHERE Id = 3"]
        E["_db.Dogs.Add(newDog)"] -->|"translates to"| F["INSERT INTO Dogs VALUES (...)"]
        G["_db.Dogs.Remove(dog)"] -->|"translates to"| H["DELETE FROM Dogs WHERE Id = ..."]
        I["_db.SaveChangesAsync()"] -->|"executes"| J["Pending SQL commands"]
    end
```

### Important: SaveChangesAsync()

`Add()` and `Remove()` don't immediately hit the database. They queue up changes. `SaveChangesAsync()` sends all queued changes to SQL Server in a single transaction:

```mermaid
sequenceDiagram
    participant Code as C# Code
    participant CT as Change Tracker
    participant DB as SQL Server

    Code->>CT: _db.Dogs.Add(newDog)
    Note over CT: Tracks newDog as "Added"

    Code->>CT: _db.SaveChangesAsync()
    CT->>DB: BEGIN TRANSACTION
    CT->>DB: INSERT INTO Dogs (Name, Breed, Age, Notes) VALUES (...)
    CT->>DB: COMMIT
    DB-->>CT: Success
    CT-->>Code: Returns number of rows affected
```

---

## Entity Framework Core Migrations

Migrations keep your database schema in sync with your C# models. When you change a model, you create a new migration, and EF generates the SQL to update the database.

### The Migration Workflow

```mermaid
graph TD
    A[Change your Model<br/>e.g., add a property] --> B["Run: dotnet ef migrations add MigrationName"]
    B --> C[EF compares Model vs.<br/>last snapshot]
    C --> D[Generates migration file<br/>in Migrations/ folder]
    D --> E["Run: dotnet ef database update"]
    E --> F[EF runs pending migrations<br/>against the database]
    F --> G[Database schema updated]
```

### What's Inside a Migration?

When we ran `dotnet ef migrations add InitialCreate`, EF generated a file like this:

```csharp
public partial class InitialCreate : Migration
{
    // This runs when you apply the migration (dotnet ef database update)
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Dogs",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),  // Auto-increment
                Name = table.Column<string>(maxLength: 100, nullable: false),
                Breed = table.Column<string>(maxLength: 50, nullable: false),
                Age = table.Column<int>(nullable: false),
                Notes = table.Column<string>(maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Dogs", x => x.Id);
            });
    }

    // This runs if you revert the migration (dotnet ef migrations remove)
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Dogs");
    }
}
```

### Common Migration Commands

| Command | What It Does |
|---------|-------------|
| `dotnet ef migrations add <Name>` | Create a new migration based on model changes |
| `dotnet ef database update` | Apply all pending migrations to the database |
| `dotnet ef migrations remove` | Delete the last migration (only if not yet applied) |
| `dotnet ef migrations list` | Show all migrations and which are applied |
| `dotnet ef database drop` | Delete the entire database (careful!) |

### Example: Adding a New Property

If you wanted to add a `Color` property to the Dog model:

```csharp
// 1. Add the property to Dog.cs
[MaxLength(30)]
public string? Color { get; set; }
```

```bash
# 2. Create a migration
dotnet ef migrations add AddDogColor

# 3. Apply it
dotnet ef database update
```

EF generates an `ALTER TABLE Dogs ADD Color NVARCHAR(30) NULL` migration automatically.

---

## How EF Core Maps Types

EF Core automatically converts between C# types and SQL Server types:

| C# Type | SQL Server Type | Notes |
|---------|----------------|-------|
| `int` | `INT` | |
| `string` | `NVARCHAR(max)` | Use `[MaxLength]` to set a limit |
| `string?` | `NVARCHAR(max) NULL` | Nullable column |
| `bool` | `BIT` | |
| `DateTime` | `DATETIME2` | |
| `decimal` | `DECIMAL(18,2)` | |
| `double` | `FLOAT` | |

---

## The __EFMigrationsHistory Table

EF Core creates a hidden table called `__EFMigrationsHistory` in your database. It tracks which migrations have been applied:

| MigrationId | ProductVersion |
|-------------|---------------|
| 20260301214702_InitialCreate | 10.0.3 |

This is how `dotnet ef database update` knows which migrations are pending — it compares the `Migrations/` folder against this table.

---

[Back to README](../README.md) | [Previous: Architecture Overview](02-architecture.md) | [Next: Razor Pages Explained](04-razor-pages.md)
