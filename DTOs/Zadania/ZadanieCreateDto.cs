using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.DTOs.Zadania;

public class ZadanieCreateDto
{
    [Required]
    [MaxLength(120)]
    public string Tytul { get; set; } = string.Empty;

    [MaxLength(700)]
    public string? Opis { get; set; }

    public int ProjektId { get; set; }

    public string? AssignedUserId { get; set; }
}
