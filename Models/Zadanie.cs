using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Models;

public class Zadanie
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Tytul { get; set; } = string.Empty;

    [MaxLength(700)]
    public string? Opis { get; set; }

    public bool CzyWykonane { get; set; }

    public DateTime DataUtworzenia { get; set; } = DateTime.UtcNow;

    public int ProjektId { get; set; }

    public Projekt? Projekt { get; set; }

    public string? AssignedUserId { get; set; }

    public ApplicationUser? AssignedUser { get; set; }
}
