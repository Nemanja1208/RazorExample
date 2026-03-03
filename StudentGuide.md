# Build a CRUD Web App with ASP.NET Core Razor Pages

## What You Will Build

A web application to manage a list of dogs. You will be able to **C**reate, **R**ead, **U**pdate, and **D**elete dog records stored in a SQL Server database. This is called a **CRUD** application and it is the foundation of most web apps.

**Technologies used:**

- ASP.NET Core 10 (Razor Pages)
- Entity Framework Core (ORM for database access)
- SQL Server Express (database)
- Bootstrap 5 (styling)

---

## Prerequisites

Before you begin, make sure you have the following installed:

1. **Visual Studio 2022** (Community edition is free) with the **ASP.NET and web development** workload
   - OR **Visual Studio Code** with the C# Dev Kit extension
2. **.NET 10 SDK** &mdash; download from [https://dotnet.microsoft.com](https://dotnet.microsoft.com)
3. **SQL Server Express** &mdash; download from [https://www.microsoft.com/en-us/sql-server/sql-server-downloads](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

Verify your .NET installation by opening a terminal and running:

```
dotnet --version
```

You should see `10.0.x` or similar.

---

## Step 1: Create the Project

Open a terminal and navigate to the folder where you want to create your project. Then run:

```bash
dotnet new webapp -n RazorExample
cd RazorExample
```

This creates a new ASP.NET Core Razor Pages project with the default template (includes Bootstrap, jQuery, a layout, and some starter pages).

**Verify it works** by running:

```bash
dotnet run
```

Open the URL shown in the terminal (usually `https://localhost:5001` or similar). You should see the default welcome page. Press `Ctrl+C` to stop the server.

---

## Step 2: Add NuGet Packages

We need Entity Framework Core to talk to our SQL Server database. Install two packages:

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

- **`EntityFrameworkCore.SqlServer`** &mdash; the database provider that lets EF Core communicate with SQL Server
- **`EntityFrameworkCore.Tools`** &mdash; gives us migration commands to create/update our database schema

---

## Step 3: Create the Model

A **model** is a C# class that represents a table in your database. Each property becomes a column.

Create a `Models` folder in the project root, then create a file called `Dog.cs` inside it:

**`Models/Dog.cs`**

```csharp
using System.ComponentModel.DataAnnotations;

namespace RazorExample.Models;

public class Dog
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Breed { get; set; } = string.Empty;

    [Range(0, 30)]
    public int Age { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}
```

### What each part does:

| Code | Purpose |
|------|---------|
| `public int Id` | Primary key. EF Core auto-generates this as an identity column. |
| `[Required]` | This field cannot be empty. The form will show an error if the user leaves it blank. |
| `[MaxLength(100)]` | Limits the string to 100 characters in both the database and validation. |
| `[Range(0, 30)]` | The value must be between 0 and 30. |
| `string?` | The `?` means this field is **nullable** (optional). |
| `= string.Empty` | Default value so the property is never null for required strings. |

---

## Step 4: Create the Database Context

The **DbContext** is the bridge between your C# code and the database. It manages the connection and lets you query/save data.

Create a `Data` folder in the project root, then create a file called `AppDbContext.cs`:

**`Data/AppDbContext.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using RazorExample.Models;

namespace RazorExample.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Dog> Dogs => Set<Dog>();
}
```

### What each part does:

- **`: DbContext`** &mdash; inherits from Entity Framework's base class
- **Constructor** &mdash; accepts configuration options (like the connection string) through dependency injection
- **`DbSet<Dog> Dogs`** &mdash; represents the `Dogs` table. You use this property to query and save `Dog` objects.

---

## Step 5: Configure the Connection String

Open **`appsettings.json`** and add a `ConnectionStrings` section:

**`appsettings.json`**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=RazorExampleDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### Breaking down the connection string:

| Part | Meaning |
|------|---------|
| `Server=.\SQLEXPRESS` | Connect to SQL Server Express on your local machine |
| `Database=RazorExampleDb` | The database name (EF Core will create it for you) |
| `Trusted_Connection=True` | Use your Windows login instead of a password |
| `TrustServerCertificate=True` | Trust the local dev certificate |

> **Note:** If your SQL Server instance has a different name, replace `.\SQLEXPRESS` with your server name. You can find it in SQL Server Management Studio.

---

## Step 6: Register the DbContext in Program.cs

Open **`Program.cs`** and register the database context so the app knows how to connect. Add the highlighted lines:

**`Program.cs`**

```csharp
using Microsoft.EntityFrameworkCore;       // <-- ADD THIS
using RazorExample.Data;                   // <-- ADD THIS

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>              // <-- ADD THIS
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));  // <-- ADD THIS

builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
```

The `AddDbContext` line tells the app:
1. Use `AppDbContext` as our database context
2. Use SQL Server as the database provider
3. Read the connection string from `appsettings.json`

---

## Step 7: Create the Database with Migrations

**Migrations** are how EF Core creates and updates your database schema based on your model classes.

Run these commands in your terminal:

```bash
dotnet ef migrations add InitialCreate
```

This generates a migration file in a `Migrations/` folder. It contains the SQL instructions to create the `Dogs` table.

Now apply the migration to actually create the database:

```bash
dotnet ef database update
```

If everything worked, you now have a `RazorExampleDb` database with a `Dogs` table on your SQL Server.

> **Troubleshooting:** If you get an error about `dotnet ef` not being found, install it with:
> ```bash
> dotnet tool install --global dotnet-ef
> ```

---

## Step 8: Create the Dogs Razor Pages

Now we'll create the CRUD pages. First, create a `Dogs` folder inside `Pages/`:

```
Pages/
  Dogs/
    Index.cshtml        <-- List all dogs
    Index.cshtml.cs
    Create.cshtml       <-- Add a new dog
    Create.cshtml.cs
    Details.cshtml      <-- View one dog
    Details.cshtml.cs
    Edit.cshtml         <-- Edit a dog
    Edit.cshtml.cs
    Delete.cshtml       <-- Delete a dog
    Delete.cshtml.cs
```

Each Razor Page has two files:
- **`.cshtml`** &mdash; the HTML template (the View)
- **`.cshtml.cs`** &mdash; the C# code-behind (the logic)

---

### 8a: Index Page (List All Dogs)

**`Pages/Dogs/Index.cshtml.cs`**

```csharp
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorExample.Data;
using RazorExample.Models;

namespace RazorExample.Pages.Dogs;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public List<Dog> Dogs { get; set; } = [];

    public async Task OnGetAsync()
    {
        Dogs = await _db.Dogs.ToListAsync();
    }
}
```

**What's happening:**

1. The constructor receives `AppDbContext` through **dependency injection** (the framework creates it for us)
2. `OnGetAsync()` runs when the page loads (HTTP GET request)
3. It queries all dogs from the database and stores them in the `Dogs` property
4. The `async`/`await` pattern means the app doesn't freeze while waiting for the database

**`Pages/Dogs/Index.cshtml`**

```html
@page
@model RazorExample.Pages.Dogs.IndexModel
@{
    ViewData["Title"] = "Dogs";
}

<h1>Dogs</h1>

<p>
    <a asp-page="Create" class="btn btn-primary">Add New Dog</a>
</p>

<table class="table table-striped">
    <thead>
        <tr>
            <th>Name</th>
            <th>Breed</th>
            <th>Age</th>
            <th>Notes</th>
            <th></th>
        </tr>
    </thead>
    <tbody>
        @foreach (var dog in Model.Dogs)
        {
            <tr>
                <td>@dog.Name</td>
                <td>@dog.Breed</td>
                <td>@dog.Age</td>
                <td>@dog.Notes</td>
                <td>
                    <a asp-page="./Edit" asp-route-id="@dog.Id" class="btn btn-sm btn-warning">Edit</a>
                    <a asp-page="./Details" asp-route-id="@dog.Id" class="btn btn-sm btn-info">Details</a>
                    <a asp-page="./Delete" asp-route-id="@dog.Id" class="btn btn-sm btn-danger">Delete</a>
                </td>
            </tr>
        }
    </tbody>
</table>
```

**Key concepts:**

- **`@page`** &mdash; marks this as a Razor Page (required on every page)
- **`@model`** &mdash; connects this HTML to the C# code-behind class
- **`asp-page="Create"`** &mdash; a **Tag Helper** that generates a link to the Create page
- **`asp-route-id="@dog.Id"`** &mdash; passes the dog's ID as a route parameter (e.g., `/Dogs/Edit/5`)
- **`@foreach`** &mdash; loops through the dogs and renders a table row for each one
- **`Model.Dogs`** &mdash; accesses the `Dogs` property from the code-behind

---

### 8b: Create Page (Add New Dog)

**`Pages/Dogs/Create.cshtml.cs`**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorExample.Data;
using RazorExample.Models;

namespace RazorExample.Pages.Dogs;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Dog Dog { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        _db.Dogs.Add(Dog);
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
```

**Key concepts:**

- **`[BindProperty]`** &mdash; automatically maps form fields to the `Dog` object when the form is submitted
- **`OnGet()`** &mdash; displays the empty form
- **`OnPostAsync()`** &mdash; handles the form submission:
  1. Checks if validation passed (`ModelState.IsValid`)
  2. If invalid, re-displays the form with error messages
  3. If valid, adds the dog to the database and redirects to the list

**`Pages/Dogs/Create.cshtml`**

```html
@page
@model RazorExample.Pages.Dogs.CreateModel
@{
    ViewData["Title"] = "Add Dog";
}

<h1>Add Dog</h1>

<div class="row">
    <div class="col-md-4">
        <form method="post">
            <div asp-validation-summary="ModelOnly" class="text-danger"></div>
            <div class="mb-3">
                <label asp-for="Dog.Name" class="form-label"></label>
                <input asp-for="Dog.Name" class="form-control" />
                <span asp-validation-for="Dog.Name" class="text-danger"></span>
            </div>
            <div class="mb-3">
                <label asp-for="Dog.Breed" class="form-label"></label>
                <input asp-for="Dog.Breed" class="form-control" />
                <span asp-validation-for="Dog.Breed" class="text-danger"></span>
            </div>
            <div class="mb-3">
                <label asp-for="Dog.Age" class="form-label"></label>
                <input asp-for="Dog.Age" class="form-control" />
                <span asp-validation-for="Dog.Age" class="text-danger"></span>
            </div>
            <div class="mb-3">
                <label asp-for="Dog.Notes" class="form-label"></label>
                <textarea asp-for="Dog.Notes" class="form-control"></textarea>
                <span asp-validation-for="Dog.Notes" class="text-danger"></span>
            </div>
            <button type="submit" class="btn btn-primary">Create</button>
            <a asp-page="Index" class="btn btn-secondary">Cancel</a>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

**Key concepts:**

- **`asp-for="Dog.Name"`** &mdash; binds the input to the `Dog.Name` property (generates the correct `name`, `id`, and `type` attributes)
- **`asp-validation-for`** &mdash; displays validation error messages next to each field
- **`asp-validation-summary="ModelOnly"`** &mdash; shows model-level errors at the top
- **`@section Scripts`** &mdash; includes the jQuery validation scripts for client-side validation
- **`<form method="post">`** &mdash; submitting this form triggers `OnPostAsync()` in the code-behind

---

### 8c: Details Page (View One Dog)

**`Pages/Dogs/Details.cshtml.cs`**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorExample.Data;
using RazorExample.Models;

namespace RazorExample.Pages.Dogs;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db) => _db = db;

    public Dog Dog { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var dog = await _db.Dogs.FindAsync(id);
        if (dog is null) return NotFound();

        Dog = dog;
        return Page();
    }
}
```

**Key concepts:**

- **`int id`** parameter &mdash; comes from the route (e.g., `/Dogs/Details/5`)
- **`FindAsync(id)`** &mdash; looks up a dog by its primary key
- **`NotFound()`** &mdash; returns a 404 page if the dog doesn't exist

**`Pages/Dogs/Details.cshtml`**

```html
@page "{id:int}"
@model RazorExample.Pages.Dogs.DetailsModel
@{
    ViewData["Title"] = "Dog Details";
}

<h1>Dog Details</h1>

<div>
    <dl class="row">
        <dt class="col-sm-2">Name</dt>
        <dd class="col-sm-10">@Model.Dog.Name</dd>
        <dt class="col-sm-2">Breed</dt>
        <dd class="col-sm-10">@Model.Dog.Breed</dd>
        <dt class="col-sm-2">Age</dt>
        <dd class="col-sm-10">@Model.Dog.Age</dd>
        <dt class="col-sm-2">Notes</dt>
        <dd class="col-sm-10">@Model.Dog.Notes</dd>
    </dl>
</div>

<a asp-page="./Edit" asp-route-id="@Model.Dog.Id" class="btn btn-warning">Edit</a>
<a asp-page="Index" class="btn btn-secondary">Back to List</a>
```

**Key concepts:**

- **`@page "{id:int}"`** &mdash; defines a **route constraint**. The `{id:int}` part means this page expects an integer in the URL (e.g., `/Dogs/Details/5`). If someone visits `/Dogs/Details/abc`, they'll get a 404.
- **`<dl>`, `<dt>`, `<dd>`** &mdash; HTML description list, used to display label/value pairs

---

### 8d: Edit Page (Update a Dog)

**`Pages/Dogs/Edit.cshtml.cs`**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorExample.Data;
using RazorExample.Models;

namespace RazorExample.Pages.Dogs;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;

    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Dog Dog { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var dog = await _db.Dogs.FindAsync(id);
        if (dog is null) return NotFound();

        Dog = dog;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        _db.Attach(Dog).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
```

**Key concepts:**

- **`OnGetAsync(int id)`** &mdash; loads the existing dog from the database to pre-fill the form
- **`_db.Attach(Dog).State = EntityState.Modified`** &mdash; tells EF Core "this object came from outside the context, and all its properties have been changed, so update everything in the database"
- This is different from Create because we're updating an existing record, not adding a new one

**`Pages/Dogs/Edit.cshtml`**

```html
@page "{id:int}"
@model RazorExample.Pages.Dogs.EditModel
@{
    ViewData["Title"] = "Edit Dog";
}

<h1>Edit Dog</h1>

<div class="row">
    <div class="col-md-4">
        <form method="post">
            <div asp-validation-summary="ModelOnly" class="text-danger"></div>
            <input type="hidden" asp-for="Dog.Id" />
            <div class="mb-3">
                <label asp-for="Dog.Name" class="form-label"></label>
                <input asp-for="Dog.Name" class="form-control" />
                <span asp-validation-for="Dog.Name" class="text-danger"></span>
            </div>
            <div class="mb-3">
                <label asp-for="Dog.Breed" class="form-label"></label>
                <input asp-for="Dog.Breed" class="form-control" />
                <span asp-validation-for="Dog.Breed" class="text-danger"></span>
            </div>
            <div class="mb-3">
                <label asp-for="Dog.Age" class="form-label"></label>
                <input asp-for="Dog.Age" class="form-control" />
                <span asp-validation-for="Dog.Age" class="text-danger"></span>
            </div>
            <div class="mb-3">
                <label asp-for="Dog.Notes" class="form-label"></label>
                <textarea asp-for="Dog.Notes" class="form-control"></textarea>
                <span asp-validation-for="Dog.Notes" class="text-danger"></span>
            </div>
            <button type="submit" class="btn btn-primary">Save</button>
            <a asp-page="Index" class="btn btn-secondary">Cancel</a>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

**Key concepts:**

- **`<input type="hidden" asp-for="Dog.Id" />`** &mdash; this is critical! The ID must be included in the form (but hidden from the user) so the server knows which dog to update.
- The rest of the form is identical to Create, but the fields will be pre-filled with the existing dog's data.

---

### 8e: Delete Page (Remove a Dog)

**`Pages/Dogs/Delete.cshtml.cs`**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorExample.Data;
using RazorExample.Models;

namespace RazorExample.Pages.Dogs;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Dog Dog { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var dog = await _db.Dogs.FindAsync(id);
        if (dog is null) return NotFound();

        Dog = dog;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var dog = await _db.Dogs.FindAsync(Dog.Id);
        if (dog is null) return NotFound();

        _db.Dogs.Remove(dog);
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
```

**Key concepts:**

- **`OnGetAsync`** &mdash; loads the dog so the user can see what they're about to delete
- **`OnPostAsync`** &mdash; re-fetches the dog from the database (to make sure it still exists), then removes it
- We don't just delete by ID directly &mdash; we find the full entity first, which is a safer pattern

**`Pages/Dogs/Delete.cshtml`**

```html
@page "{id:int}"
@model RazorExample.Pages.Dogs.DeleteModel
@{
    ViewData["Title"] = "Delete Dog";
}

<h1>Delete Dog</h1>

<h3>Are you sure you want to delete this?</h3>

<div>
    <dl class="row">
        <dt class="col-sm-2">Name</dt>
        <dd class="col-sm-10">@Model.Dog.Name</dd>
        <dt class="col-sm-2">Breed</dt>
        <dd class="col-sm-10">@Model.Dog.Breed</dd>
        <dt class="col-sm-2">Age</dt>
        <dd class="col-sm-10">@Model.Dog.Age</dd>
        <dt class="col-sm-2">Notes</dt>
        <dd class="col-sm-10">@Model.Dog.Notes</dd>
    </dl>
</div>

<form method="post">
    <input type="hidden" asp-for="Dog.Id" />
    <button type="submit" class="btn btn-danger">Delete</button>
    <a asp-page="Index" class="btn btn-secondary">Cancel</a>
</form>
```

**Key concepts:**

- This is a **confirmation page** &mdash; it shows the dog's details and asks "Are you sure?"
- The hidden `Dog.Id` field is sent with the POST so the server knows which dog to delete
- The Delete button is styled red (`btn-danger`) to signal a destructive action

---

## Step 9: Add a Navigation Link

Open **`Pages/Shared/_Layout.cshtml`** and add a link to the Dogs page in the navbar. Find the `<ul class="navbar-nav">` section and add this line:

```html
<li class="nav-item">
    <a class="nav-link text-dark" asp-area="" asp-page="/Dogs/Index">Dogs</a>
</li>
```

Place it after the Home link so users can navigate to the Dogs section from any page.

---

## Step 10: Run the Application

Start the application:

```bash
dotnet run
```

Open your browser and navigate to the URL shown in the terminal. Click **Dogs** in the navigation bar. You should see an empty table with an "Add New Dog" button.

Try the full CRUD workflow:

1. Click **Add New Dog** and fill in the form &rarr; the dog appears in the table
2. Click **Details** on a dog &rarr; see its full information
3. Click **Edit** on a dog &rarr; change some fields and save
4. Click **Delete** on a dog &rarr; confirm deletion

---

## Project Summary

Here's what you built and how the pieces connect:

```
Browser Request
      |
      v
  Program.cs           -- configures services and middleware
      |
      v
  Razor Page (.cshtml.cs)  -- handles the request (OnGet/OnPost)
      |
      v
  AppDbContext          -- talks to SQL Server via Entity Framework
      |
      v
  Dog Model            -- defines the data shape
      |
      v
  SQL Server           -- stores the data
      |
      v
  Razor Page (.cshtml)     -- renders the HTML response
      |
      v
  _Layout.cshtml       -- wraps the page in the shared layout
      |
      v
Browser Response
```

### Key Patterns to Remember

| Pattern | Where You Saw It |
|---------|-----------------|
| **Dependency Injection** | `AppDbContext` injected into every PageModel constructor |
| **Model Binding** | `[BindProperty]` maps form data to C# objects |
| **Data Annotations** | `[Required]`, `[MaxLength]`, `[Range]` on the Dog model |
| **Async/Await** | Every database call uses `async Task` and `await` |
| **Tag Helpers** | `asp-for`, `asp-page`, `asp-route-id` in the HTML |
| **Separation of Concerns** | Model, Data, and Pages in separate folders |

---

## Common Errors and Fixes

| Error | Fix |
|-------|-----|
| `Cannot connect to SQL Server` | Make sure SQL Server Express is running. Check your connection string in `appsettings.json`. |
| `dotnet ef not found` | Run `dotnet tool install --global dotnet-ef` |
| `Migration failed` | Double-check your `Dog.cs` model for typos. Delete the `Migrations` folder and re-run `dotnet ef migrations add InitialCreate`. |
| `Validation errors on form submit` | Check that required fields are filled in. Look at the `[Required]` and `[Range]` attributes on your model. |
| `404 on /Dogs` | Make sure your files are in `Pages/Dogs/` (capital D) and have `@page` at the top of each `.cshtml` file. |
| `NullReferenceException` | Make sure you initialized your properties (e.g., `= new()` or `= []`). |

---

## Challenge Exercises

Once you have the basic app working, try these on your own:

1. **Add a new field** &mdash; add a `Color` property to the `Dog` model, create a new migration, update all the pages
2. **Add sorting** &mdash; make the table headers clickable to sort by that column
3. **Add search** &mdash; add a text box above the table that filters dogs by name
4. **Add a second entity** &mdash; create an `Owner` model and link it to `Dog` with a foreign key
5. **Style it** &mdash; customize the CSS in `wwwroot/css/site.css` to make the app your own
