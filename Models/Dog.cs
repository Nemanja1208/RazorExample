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
