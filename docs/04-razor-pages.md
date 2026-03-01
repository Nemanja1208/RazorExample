# 4. Razor Pages Explained

[Back to README](../README.md) | [Previous: Model & Database](03-model-and-database.md) | [Next: CRUD Operations](05-crud-operations.md)

---

## What Are Razor Pages?

Razor Pages is a **page-based** web framework in ASP.NET Core. Each page is a self-contained unit with its own HTML template and C# logic. It's simpler than the MVC (Model-View-Controller) pattern for page-focused scenarios.

```mermaid
graph TD
    subgraph "MVC Pattern (more complex)"
        A[Controller] --> B[View]
        A --> C[Model]
    end

    subgraph "Razor Pages (simpler)"
        D["Page (.cshtml)<br/>Template + Logic in one place"]
        D --> E[Model]
    end
```

---

## The Two-File Convention

Every Razor Page consists of **two files** that work together:

```mermaid
graph TB
    subgraph "Create.cshtml (The View)"
        A["HTML template<br/>with embedded C# using @<br/><br/>Defines what the user SEES"]
    end

    subgraph "Create.cshtml.cs (The PageModel)"
        B["C# class<br/>with handler methods<br/><br/>Defines what the page DOES<br/>OnGet(), OnPost()"]
    end

    A -->|"accesses data via<br/>@Model.PropertyName"| B
    B -->|"provides data to<br/>the template"| A
```

| File | Purpose | Analogy |
|------|---------|---------|
| `.cshtml` | HTML template with embedded C# (`@` syntax) | The "face" — what users see |
| `.cshtml.cs` | C# class with handler methods | The "brain" — what happens when users interact |

---

## Razor Syntax Basics

The `.cshtml` files use the **Razor syntax** — a mix of HTML and C# where `@` switches to C# mode:

```html
<!-- Output a C# expression -->
<p>The dog's name is @Model.Dog.Name</p>

<!-- C# code block -->
@{
    ViewData["Title"] = "My Page";
    var greeting = "Hello";
}

<!-- Conditional rendering -->
@if (Model.Dogs.Count == 0)
{
    <p>No dogs found.</p>
}

<!-- Looping -->
@foreach (var dog in Model.Dogs)
{
    <tr>
        <td>@dog.Name</td>
        <td>@dog.Breed</td>
    </tr>
}
```

---

## The PageModel Class

The `.cshtml.cs` file contains a class that inherits from `PageModel`. This class handles HTTP requests:

```csharp
public class IndexModel : PageModel     // Inherits from PageModel
{
    private readonly AppDbContext _db;   // Database access (injected via DI)

    public IndexModel(AppDbContext db)   // Constructor — DI provides the DbContext
        => _db = db;

    public List<Dog> Dogs { get; set; } = [];   // Data exposed to the .cshtml template

    public async Task OnGetAsync()       // Runs when the page receives a GET request
    {
        Dogs = await _db.Dogs.ToListAsync();
    }
}
```

### Handler Methods

Handler methods follow the naming convention `On{HttpVerb}{OptionalSuffix}`:

```mermaid
graph TD
    A["GET /Dogs/Create"] -->|"matched to"| B["OnGet() or OnGetAsync()"]
    C["POST /Dogs/Create"] -->|"matched to"| D["OnPost() or OnPostAsync()"]
    E["DELETE /Dogs/Delete/3"] -->|"matched to"| F["OnDelete() or OnDeleteAsync()"]
```

| HTTP Request | Handler Method | When It Runs |
|-------------|---------------|-------------|
| `GET /Dogs` | `OnGetAsync()` | User navigates to the page |
| `POST /Dogs/Create` | `OnPostAsync()` | User submits a form |

> The `Async` suffix is a C# convention for methods that return `Task`. Both `OnGet()` and `OnGetAsync()` work — use `Async` when doing database or I/O operations.

### Return Types

Handler methods return `IActionResult` to tell ASP.NET what to do next:

```mermaid
graph TD
    A["return Page()"] -->|"Renders"| B["The .cshtml template<br/>(stays on same page)"]
    C["return RedirectToPage('Index')"] -->|"Redirects browser to"| D["/Dogs/Index"]
    E["return NotFound()"] -->|"Returns"| F["HTTP 404 error page"]
```

---

## Layout Pages

The **layout** is a master template that wraps every page. It defines the common HTML structure (nav bar, footer, CSS/JS includes).

```mermaid
graph TD
    subgraph "_Layout.cshtml"
        A["&lt;html&gt;<br/>&lt;head&gt; ... &lt;/head&gt;<br/>&lt;body&gt;<br/>  &lt;nav&gt; ... &lt;/nav&gt;"]
        B["@RenderBody()"]
        C["  &lt;footer&gt; ... &lt;/footer&gt;<br/>&lt;/body&gt;<br/>&lt;/html&gt;"]
    end

    subgraph "Dogs/Index.cshtml"
        D["&lt;h1&gt;Dogs&lt;/h1&gt;<br/>&lt;table&gt; ... &lt;/table&gt;"]
    end

    B -->|"injects"| D

    subgraph "Final HTML sent to browser"
        E["&lt;html&gt;<br/>&lt;head&gt; ... &lt;/head&gt;<br/>&lt;body&gt;<br/>  &lt;nav&gt; ... &lt;/nav&gt;<br/>  &lt;h1&gt;Dogs&lt;/h1&gt;<br/>  &lt;table&gt; ... &lt;/table&gt;<br/>  &lt;footer&gt; ... &lt;/footer&gt;<br/>&lt;/body&gt;<br/>&lt;/html&gt;"]
    end
```

### How Layout Assignment Works

Two special files control this:

**`_ViewStart.cshtml`** — sets the default layout for all pages:
```csharp
@{
    Layout = "_Layout";
}
```

**`_ViewImports.cshtml`** — adds global `using` statements and tag helpers:
```csharp
@using RazorExample
@namespace RazorExample.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

---

## Tag Helpers

Tag Helpers are special HTML attributes (prefixed with `asp-`) that ASP.NET processes on the server. They generate correct URLs, form actions, and validation markup automatically.

### Link Tag Helpers

```html
<!-- Instead of hardcoding URLs: -->
<a href="/Dogs/Edit?id=3">Edit</a>

<!-- Use tag helpers (generates correct URLs automatically): -->
<a asp-page="./Edit" asp-route-id="3">Edit</a>
```

### Form Tag Helpers

```html
<!-- asp-for binds an input to a model property -->
<label asp-for="Dog.Name" class="form-label"></label>
<input asp-for="Dog.Name" class="form-control" />
<span asp-validation-for="Dog.Name" class="text-danger"></span>
```

What `asp-for="Dog.Name"` generates:

```html
<label for="Dog_Name" class="form-label">Name</label>
<input type="text" id="Dog_Name" name="Dog.Name"
       class="form-control"
       data-val="true"
       data-val-required="The Name field is required."
       data-val-maxlength="The field Name must be a string with a maximum length of 100."
       data-val-maxlength-max="100"
       value="" />
<span class="text-danger field-validation-valid"
      data-valmsg-for="Dog.Name"
      data-valmsg-replace="true"></span>
```

It automatically:
- Sets the `name` attribute for model binding
- Reads `[Required]` and `[MaxLength]` from the model and adds client-side validation attributes
- Sets the correct `type` (text, number, etc.) based on the property type

```mermaid
graph LR
    A["[Required, MaxLength(100)]<br/>on Dog.Name"] --> B["asp-for='Dog.Name'<br/>Tag Helper"]
    B --> C["Generated HTML with<br/>validation attributes"]
    C --> D["jQuery Validation<br/>validates in browser"]
```

### Validation Summary

```html
<div asp-validation-summary="ModelOnly" class="text-danger"></div>
```

This renders a list of all model-level validation errors (errors not tied to a specific field).

---

## [BindProperty] — Two-Way Data Binding

The `[BindProperty]` attribute on a PageModel property tells ASP.NET to **automatically fill it from form data** when a POST request arrives:

```mermaid
sequenceDiagram
    participant Browser
    participant ASP as ASP.NET Core
    participant PM as CreateModel

    Note over Browser: User fills form:<br/>Name = "Rex"<br/>Breed = "Labrador"<br/>Age = 3

    Browser->>ASP: POST /Dogs/Create<br/>Body: Dog.Name=Rex&Dog.Breed=Labrador&Dog.Age=3

    Note over ASP: Model Binding kicks in.<br/>[BindProperty] tells ASP.NET<br/>to map form fields to Dog object

    ASP->>PM: OnPostAsync() called<br/>Dog property is already populated

    Note over PM: Dog.Name = "Rex"<br/>Dog.Breed = "Labrador"<br/>Dog.Age = 3
```

Without `[BindProperty]`, you'd have to manually read form values:
```csharp
// Without [BindProperty] — tedious, error-prone
var name = Request.Form["Dog.Name"];
var breed = Request.Form["Dog.Breed"];
```

With `[BindProperty]` — automatic:
```csharp
[BindProperty]
public Dog Dog { get; set; } = new();  // Automatically populated from form data on POST
```

---

## Anti-Forgery Tokens

When you use `<form method="post">` with tag helpers, ASP.NET automatically adds a hidden **anti-forgery token**:

```html
<form method="post">
    <!-- ASP.NET secretly adds this: -->
    <input name="__RequestVerificationToken" type="hidden" value="CfDJ8..." />
    <!-- Your form fields -->
</form>
```

On POST, ASP.NET verifies this token matches. This prevents **Cross-Site Request Forgery (CSRF)** attacks — where a malicious site tricks a user's browser into submitting a form to your site.

```mermaid
graph TD
    A["User loads /Dogs/Create"] --> B["Server generates unique token<br/>embeds in form + cookie"]
    B --> C["User submits form"]
    C --> D{"Token in form body<br/>matches token in cookie?"}
    D -->|Yes| E["Process the request"]
    D -->|No| F["Reject — possible CSRF attack"]
```

---

## The @section Directive

Layouts can define **sections** — placeholders for page-specific content. Our layout has:

```html
<!-- In _Layout.cshtml (at the bottom, before </body>) -->
@await RenderSectionAsync("Scripts", required: false)
```

Pages can inject content into this section:

```html
<!-- In Create.cshtml -->
@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

This adds jQuery validation scripts **only** on pages with forms (Create, Edit), keeping other pages lighter.

---

[Back to README](../README.md) | [Previous: Model & Database](03-model-and-database.md) | [Next: CRUD Operations](05-crud-operations.md)
