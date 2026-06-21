using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.DTOs.Zadania;

public class ZadanieUpdateDto
{
    [Required]
    [MaxLength(120)]
    public string Tytul { get; set; } = string.Empty;

    [MaxLength(700)]
    public string? Opis { get; set; }

    public bool CzyWykonane { get; set; }

    public string? AssignedUserId { get; set; }
}
