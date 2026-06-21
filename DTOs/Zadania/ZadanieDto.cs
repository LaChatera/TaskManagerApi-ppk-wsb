namespace TaskManagerApi.DTOs.Zadania;

public class ZadanieDto
{
    public int Id { get; set; }
    public string Tytul { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public bool CzyWykonane { get; set; }
    public DateTime DataUtworzenia { get; set; }
    public int ProjektId { get; set; }
    public string? AssignedUserId { get; set; }
}
