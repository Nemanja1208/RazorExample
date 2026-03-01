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
