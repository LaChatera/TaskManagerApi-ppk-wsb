using Microsoft.AspNetCore.Identity;

namespace TaskManagerApi.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Projekt> Projekty { get; set; } = new List<Projekt>();
    public ICollection<Zadanie> Zadania { get; set; } = new List<Zadanie>();
}
