namespace TaskManagerApi.DTOs.Projekty;

public class ProjektDto
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public DateTime DataUtworzenia { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public int LiczbaZadan { get; set; }
}
