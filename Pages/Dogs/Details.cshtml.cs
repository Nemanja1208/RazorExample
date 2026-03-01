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
