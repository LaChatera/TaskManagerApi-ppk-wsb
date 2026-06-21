using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Models;

public class Projekt
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nazwa { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Opis { get; set; }

    public DateTime DataUtworzenia { get; set; } = DateTime.UtcNow;

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser? Owner { get; set; }

    public ICollection<Zadanie> Zadania { get; set; } = new List<Zadanie>();
}
