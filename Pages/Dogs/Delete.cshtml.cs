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
