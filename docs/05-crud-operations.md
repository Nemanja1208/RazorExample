# 5. CRUD Operations Walkthrough

[Back to README](../README.md) | [Previous: Razor Pages Explained](04-razor-pages.md)

---

## CRUD Overview

CRUD stands for **Create, Read, Update, Delete** — the four basic operations for any data-driven application. Here's how they map to our pages and HTTP methods:

```mermaid
graph TD
    subgraph "CRUD Operations"
        C["CREATE<br/>Add a new dog"]
        R["READ<br/>View dogs"]
        U["UPDATE<br/>Edit a dog"]
        D["DELETE<br/>Remove a dog"]
    end

    subgraph "Pages"
        C --> CP["Dogs/Create"]
        R --> RP1["Dogs/Index (list all)"]
        R --> RP2["Dogs/Details (view one)"]
        U --> UP["Dogs/Edit"]
        D --> DP["Dogs/Delete"]
    end

    subgraph "HTTP Methods"
        CP --> |"GET → show form<br/>POST → save dog"| CM["GET + POST"]
        RP1 --> |"GET → fetch all"| RM1["GET"]
        RP2 --> |"GET → fetch one"| RM2["GET"]
        UP --> |"GET → show form<br/>POST → save changes"| UM["GET + POST"]
        DP --> |"GET → show confirm<br/>POST → delete"| DM["GET + POST"]
    end

    subgraph "EF Core Methods"
        CM --> |"_db.Dogs.Add()"| SQL1["INSERT"]
        RM1 --> |"_db.Dogs.ToListAsync()"| SQL2["SELECT *"]
        RM2 --> |"_db.Dogs.FindAsync(id)"| SQL3["SELECT WHERE Id="]
        UM --> |"_db.Attach().State = Modified"| SQL4["UPDATE"]
        DM --> |"_db.Dogs.Remove()"| SQL5["DELETE"]
    end
```

---

## Complete User Flow

Here's the full user journey through the application:

```mermaid
flowchart TD
    START([User opens app]) --> HOME[Home Page]
    HOME --> |"Clicks 'Dogs' in navbar"| LIST

    LIST["Dogs/Index<br/>──────────<br/>Shows table of all dogs<br/>+ 'Add New Dog' button"] --> |"Clicks 'Add New Dog'"| CREATE
    LIST --> |"Clicks 'Details'"| DETAILS
    LIST --> |"Clicks 'Edit'"| EDIT
    LIST --> |"Clicks 'Delete'"| DELETE

    CREATE["Dogs/Create<br/>──────────<br/>Empty form<br/>Name, Breed, Age, Notes"] --> |"Fills form + clicks 'Create'"| VALIDATE_C{Valid?}
    VALIDATE_C --> |"No"| CREATE
    VALIDATE_C --> |"Yes — saved to DB"| LIST

    DETAILS["Dogs/Details<br/>──────────<br/>Read-only view<br/>of one dog"] --> |"Clicks 'Back to List'"| LIST
    DETAILS --> |"Clicks 'Edit'"| EDIT

    EDIT["Dogs/Edit<br/>──────────<br/>Pre-filled form<br/>with current values"] --> |"Changes values + clicks 'Save'"| VALIDATE_E{Valid?}
    VALIDATE_E --> |"No"| EDIT
    VALIDATE_E --> |"Yes — updated in DB"| LIST

    DELETE["Dogs/Delete<br/>──────────<br/>Shows dog details<br/>'Are you sure?' prompt"] --> |"Clicks 'Delete'"| LIST
    DELETE --> |"Clicks 'Cancel'"| LIST
```

---

## 1. READ — Index Page (List All Dogs)

**URL:** `GET /Dogs`
**Files:** `Pages/Dogs/Index.cshtml` + `Index.cshtml.cs`

### What Happens

```mermaid
sequenceDiagram
    actor User
    participant Browser
    participant Index as IndexModel
    participant DB as AppDbContext
    participant SQL as SQL Server

    User->>Browser: Clicks "Dogs" in navbar
    Browser->>Index: GET /Dogs
    Index->>DB: await _db.Dogs.ToListAsync()
    DB->>SQL: SELECT [d].[Id], [d].[Name], [d].[Breed],<br/>[d].[Age], [d].[Notes] FROM [Dogs] AS [d]
    SQL-->>DB: Returns all rows
    DB-->>Index: List<Dog> with all dogs
    Index-->>Browser: Renders table with dog data
```

### The PageModel (Index.cshtml.cs)

```csharp
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    // This property holds the data that the .cshtml template will display
    public List<Dog> Dogs { get; set; } = [];

    // GET handler — runs when the page loads
    public async Task OnGetAsync()
    {
        // Fetch ALL dogs from the database
        Dogs = await _db.Dogs.ToListAsync();
    }
}
```

### The View (Index.cshtml)

```html
@page
@model RazorExample.Pages.Dogs.IndexModel

<!-- Button to navigate to the Create page -->
<a asp-page="Create" class="btn btn-primary">Add New Dog</a>

<!-- Table that loops through all dogs -->
<table class="table table-striped">
    <thead>
        <tr><th>Name</th><th>Breed</th><th>Age</th><th>Notes</th><th></th></tr>
    </thead>
    <tbody>
        @foreach (var dog in Model.Dogs)    <!-- Loop through the Dogs list -->
        {
            <tr>
                <td>@dog.Name</td>          <!-- Output each property -->
                <td>@dog.Breed</td>
                <td>@dog.Age</td>
                <td>@dog.Notes</td>
                <td>
                    <!-- Action links with route parameters -->
                    <a asp-page="./Edit" asp-route-id="@dog.Id">Edit</a>
                    <a asp-page="./Details" asp-route-id="@dog.Id">Details</a>
                    <a asp-page="./Delete" asp-route-id="@dog.Id">Delete</a>
                </td>
            </tr>
        }
    </tbody>
</table>
```

`asp-route-id="@dog.Id"` appends the dog's ID to the URL. For a dog with `Id = 3`, `asp-page="./Edit" asp-route-id="3"` generates the link `/Dogs/Edit/3`.

---

## 2. CREATE — Add a New Dog

**URL:** `GET /Dogs/Create` (show form) → `POST /Dogs/Create` (save)
**Files:** `Pages/Dogs/Create.cshtml` + `Create.cshtml.cs`

### What Happens

```mermaid
sequenceDiagram
    actor User
    participant Browser
    participant Create as CreateModel
    participant DB as AppDbContext
    participant SQL as SQL Server

    User->>Browser: Clicks "Add New Dog"
    Browser->>Create: GET /Dogs/Create
    Create-->>Browser: Empty form (OnGet returns Page())

    User->>Browser: Fills in form and clicks "Create"
    Browser->>Create: POST /Dogs/Create<br/>Body: Dog.Name=Rex&Dog.Breed=Lab&Dog.Age=3

    Note over Create: Model Binding populates<br/>[BindProperty] Dog property

    Create->>Create: Check ModelState.IsValid

    alt Validation fails
        Create-->>Browser: Return Page() with errors
        Browser-->>User: Form redisplays with error messages
    else Validation passes
        Create->>DB: _db.Dogs.Add(Dog)
        Create->>DB: await _db.SaveChangesAsync()
        DB->>SQL: INSERT INTO Dogs (Name, Breed, Age, Notes)<br/>VALUES ('Rex', 'Lab', 3, NULL)
        SQL-->>DB: Success (Id = 1 assigned)
        Create-->>Browser: RedirectToPage("Index")
        Browser-->>User: Dogs list with new dog
    end
```

### The PageModel (Create.cshtml.cs)

```csharp
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]                           // Binds form data to this property on POST
    public Dog Dog { get; set; } = new();    // Initialize to avoid null

    public IActionResult OnGet() => Page();  // Just show the empty form

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)             // Check validation (from [Required], [Range], etc.)
            return Page();                   // If invalid, re-render form with error messages

        _db.Dogs.Add(Dog);                   // Mark the dog for insertion
        await _db.SaveChangesAsync();        // Execute the INSERT SQL
        return RedirectToPage("Index");      // Redirect to the list page
    }
}
```

### The Validation Flow

```mermaid
graph TD
    A["User submits form"] --> B{"Client-side validation<br/>(jQuery in browser)"}
    B -->|"Fails"| C["Error shown instantly<br/>No server request"]
    B -->|"Passes"| D["POST request sent to server"]
    D --> E{"Server-side validation<br/>(ModelState.IsValid)"}
    E -->|"Fails"| F["Return Page() with errors<br/>asp-validation-for shows messages"]
    E -->|"Passes"| G["Save to database<br/>Redirect to Index"]
```

**Why validate on both sides?**
- **Client-side**: Instant feedback, better UX, reduces server load
- **Server-side**: Security — a user can disable JavaScript or craft manual HTTP requests, so you must *always* validate on the server

---

## 3. READ — Details Page (View One Dog)

**URL:** `GET /Dogs/Details/3`
**Files:** `Pages/Dogs/Details.cshtml` + `Details.cshtml.cs`

### What Happens

```mermaid
sequenceDiagram
    actor User
    participant Browser
    participant Details as DetailsModel
    participant DB as AppDbContext
    participant SQL as SQL Server

    User->>Browser: Clicks "Details" on dog #3
    Browser->>Details: GET /Dogs/Details/3

    Note over Details: Route parameter id = 3<br/>passed to OnGetAsync(int id)

    Details->>DB: await _db.Dogs.FindAsync(3)
    DB->>SQL: SELECT TOP(1) * FROM Dogs WHERE Id = 3
    SQL-->>DB: Returns dog row

    alt Dog not found
        Details-->>Browser: return NotFound() → 404 page
    else Dog found
        Details-->>Browser: Renders details view
    end
```

### The PageModel (Details.cshtml.cs)

```csharp
public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db) => _db = db;

    public Dog Dog { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)    // "id" comes from the URL route
    {
        var dog = await _db.Dogs.FindAsync(id);            // Find by primary key
        if (dog is null) return NotFound();                 // Return 404 if not found

        Dog = dog;
        return Page();                                      // Render the view
    }
}
```

### The Route Parameter

The `@page "{id:int}"` directive at the top of the `.cshtml` file defines a route parameter:

```
@page "{id:int}"
       │    │
       │    └── Constraint: must be an integer
       └── Parameter name: matches the "id" argument in OnGetAsync(int id)
```

| URL | Matches? | id Value |
|-----|----------|----------|
| `/Dogs/Details/3` | Yes | 3 |
| `/Dogs/Details/42` | Yes | 42 |
| `/Dogs/Details/abc` | No — returns 404 | — |
| `/Dogs/Details` | No — returns 404 | — |

---

## 4. UPDATE — Edit a Dog

**URL:** `GET /Dogs/Edit/3` (show form) → `POST /Dogs/Edit/3` (save)
**Files:** `Pages/Dogs/Edit.cshtml` + `Edit.cshtml.cs`

### What Happens

```mermaid
sequenceDiagram
    actor User
    participant Browser
    participant Edit as EditModel
    participant DB as AppDbContext
    participant SQL as SQL Server

    User->>Browser: Clicks "Edit" on dog #3
    Browser->>Edit: GET /Dogs/Edit/3
    Edit->>DB: await _db.Dogs.FindAsync(3)
    DB->>SQL: SELECT TOP(1) * FROM Dogs WHERE Id = 3
    SQL-->>DB: Dog data
    Edit-->>Browser: Form pre-filled with current values

    User->>Browser: Changes name to "Max", clicks Save
    Browser->>Edit: POST /Dogs/Edit/3<br/>Body: Dog.Id=3&Dog.Name=Max&Dog.Breed=Lab&Dog.Age=3

    Note over Edit: [BindProperty] populates Dog<br/>with form data (including Id from hidden field)

    Edit->>Edit: Check ModelState.IsValid
    Edit->>DB: _db.Attach(Dog).State = Modified
    Edit->>DB: await _db.SaveChangesAsync()
    DB->>SQL: UPDATE Dogs SET Name='Max', Breed='Lab',<br/>Age=3, Notes=NULL WHERE Id = 3
    SQL-->>DB: 1 row affected
    Edit-->>Browser: RedirectToPage("Index")
```

### The PageModel (Edit.cshtml.cs)

```csharp
public class EditModel : PageModel
{
    private readonly AppDbContext _db;

    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Dog Dog { get; set; } = new();

    // GET — load the dog and show it in the form
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var dog = await _db.Dogs.FindAsync(id);
        if (dog is null) return NotFound();

        Dog = dog;           // Populate the form with current values
        return Page();
    }

    // POST — save the changes
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        // Tell EF: "I have a Dog object that already exists in the DB,
        // and ALL its properties have been modified."
        _db.Attach(Dog).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
```

### Why the Hidden Id Field?

The Edit form includes `<input type="hidden" asp-for="Dog.Id" />`. This is critical:

```mermaid
graph TD
    A["GET /Dogs/Edit/3"] --> B["Form loads with Dog data<br/>Id = 3, Name = Rex, etc."]
    B --> C["Hidden field: &lt;input type='hidden'<br/>name='Dog.Id' value='3' /&gt;"]
    C --> D["User edits fields and submits POST"]
    D --> E["Form body includes Dog.Id=3"]
    E --> F["[BindProperty] maps Dog.Id = 3"]
    F --> G["EF knows WHICH row to UPDATE<br/>WHERE Id = 3"]
```

Without the hidden `Id` field, the POST wouldn't know which dog to update.

### Attach vs. Update

`_db.Attach(Dog).State = EntityState.Modified` tells EF Core:
1. **Attach**: "This object represents an existing database row (don't try to INSERT it)"
2. **State = Modified**: "All its properties have changed (generate UPDATE for all columns)"

This is a **disconnected update** pattern — the Dog object was created from form data, not loaded from the database in the same request.

---

## 5. DELETE — Remove a Dog

**URL:** `GET /Dogs/Delete/3` (show confirmation) → `POST /Dogs/Delete/3` (delete)
**Files:** `Pages/Dogs/Delete.cshtml` + `Delete.cshtml.cs`

### What Happens

```mermaid
sequenceDiagram
    actor User
    participant Browser
    participant Delete as DeleteModel
    participant DB as AppDbContext
    participant SQL as SQL Server

    User->>Browser: Clicks "Delete" on dog #3
    Browser->>Delete: GET /Dogs/Delete/3
    Delete->>DB: await _db.Dogs.FindAsync(3)
    DB->>SQL: SELECT TOP(1) * FROM Dogs WHERE Id = 3
    Delete-->>Browser: Confirmation page showing dog details

    User->>Browser: Clicks "Delete" button to confirm
    Browser->>Delete: POST /Dogs/Delete/3<br/>Body: Dog.Id=3

    Delete->>DB: await _db.Dogs.FindAsync(Dog.Id)
    DB->>SQL: SELECT TOP(1) * FROM Dogs WHERE Id = 3

    alt Dog not found
        Delete-->>Browser: return NotFound()
    else Dog found
        Delete->>DB: _db.Dogs.Remove(dog)
        Delete->>DB: await _db.SaveChangesAsync()
        DB->>SQL: DELETE FROM Dogs WHERE Id = 3
        Delete-->>Browser: RedirectToPage("Index")
    end
```

### The PageModel (Delete.cshtml.cs)

```csharp
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Dog Dog { get; set; } = new();

    // GET — show the dog's details for confirmation
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var dog = await _db.Dogs.FindAsync(id);
        if (dog is null) return NotFound();

        Dog = dog;
        return Page();
    }

    // POST — actually delete the dog
    public async Task<IActionResult> OnPostAsync()
    {
        var dog = await _db.Dogs.FindAsync(Dog.Id);    // Re-fetch from DB
        if (dog is null) return NotFound();

        _db.Dogs.Remove(dog);                           // Mark for deletion
        await _db.SaveChangesAsync();                   // Execute DELETE SQL
        return RedirectToPage("Index");
    }
}
```

### Why Re-Fetch Before Deleting?

In `OnPostAsync`, we call `FindAsync(Dog.Id)` again instead of directly removing the bound `Dog`. This is because:

1. **Tracked entity**: EF Core needs to track the entity to generate the correct DELETE SQL. The `Dog` from `[BindProperty]` is not tracked (it came from form data).
2. **Existence check**: The dog may have been deleted by another user between the GET and POST requests. Re-fetching confirms it still exists.

---

## Summary Table

| Operation | HTTP | Handler | EF Core Method | SQL |
|-----------|------|---------|---------------|-----|
| **List all** | GET | `OnGetAsync()` | `_db.Dogs.ToListAsync()` | `SELECT * FROM Dogs` |
| **View one** | GET | `OnGetAsync(int id)` | `_db.Dogs.FindAsync(id)` | `SELECT * FROM Dogs WHERE Id = @id` |
| **Create** | GET + POST | `OnGet()` + `OnPostAsync()` | `_db.Dogs.Add(dog)` | `INSERT INTO Dogs ...` |
| **Update** | GET + POST | `OnGetAsync(int id)` + `OnPostAsync()` | `_db.Attach(dog).State = Modified` | `UPDATE Dogs SET ... WHERE Id = @id` |
| **Delete** | GET + POST | `OnGetAsync(int id)` + `OnPostAsync()` | `_db.Dogs.Remove(dog)` | `DELETE FROM Dogs WHERE Id = @id` |

---

## The POST-Redirect-GET Pattern

Notice that every POST handler ends with `RedirectToPage("Index")` instead of `return Page()`. This is the **POST-Redirect-GET (PRG)** pattern:

```mermaid
graph LR
    A["POST /Dogs/Create<br/>(saves data)"] --> B["HTTP 302 Redirect<br/>Location: /Dogs"]
    B --> C["GET /Dogs<br/>(shows updated list)"]
```

**Why?** If the POST returned the page directly, hitting the browser's refresh button would re-submit the form (creating a duplicate dog). The redirect makes the browser issue a fresh GET, so refreshing is safe.

```mermaid
graph TD
    subgraph "Without PRG (bad)"
        A1["POST → returns HTML directly"] --> B1["User hits F5 (refresh)"]
        B1 --> C1["Browser re-sends POST<br/>Duplicate data created!"]
    end

    subgraph "With PRG (good)"
        A2["POST → saves → redirects to GET"] --> B2["User hits F5 (refresh)"]
        B2 --> C2["Browser re-sends GET<br/>Just reloads the list. Safe!"]
    end
```

---

[Back to README](../README.md) | [Previous: Razor Pages Explained](04-razor-pages.md)
