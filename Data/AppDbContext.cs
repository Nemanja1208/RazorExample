using Microsoft.EntityFrameworkCore;
using RazorExample.Models;

namespace RazorExample.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Dog> Dogs => Set<Dog>();
}
