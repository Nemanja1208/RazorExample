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
