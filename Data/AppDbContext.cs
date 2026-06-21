using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Models;

namespace TaskManagerApi.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Projekt> Projekty => Set<Projekt>();
    public DbSet<Zadanie> Zadania => Set<Zadanie>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Projekt>()
            .HasOne(p => p.Owner)
            .WithMany(u => u.Projekty)
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Zadanie>()
            .HasOne(z => z.Projekt)
            .WithMany(p => p.Zadania)
            .HasForeignKey(z => z.ProjektId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Zadanie>()
            .HasOne(z => z.AssignedUser)
            .WithMany(u => u.Zadania)
            .HasForeignKey(z => z.AssignedUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
