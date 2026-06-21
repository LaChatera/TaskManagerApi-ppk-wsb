using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.DTOs.Projekty;

public class ProjektCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Nazwa { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Opis { get; set; }
}
