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
