using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs.Zadania;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers;

[ApiController]
[Authorize]
[Route("api/zadania")]
public class ZadaniaController : ControllerBase
{
    private readonly AppDbContext _context;

    public ZadaniaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ZadanieDto>>> GetAll()
    {
        var userId = GetUserId();

        var zadania = await _context.Zadania
            .Include(z => z.Projekt)
            .Where(z => z.AssignedUserId == userId || z.Projekt!.OwnerId == userId)
            .Select(z => new ZadanieDto
            {
                Id = z.Id,
                Tytul = z.Tytul,
                Opis = z.Opis,
                CzyWykonane = z.CzyWykonane,
                DataUtworzenia = z.DataUtworzenia,
                ProjektId = z.ProjektId,
                AssignedUserId = z.AssignedUserId
            })
            .ToListAsync();

        return Ok(zadania);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ZadanieDto>> GetById(int id)
    {
        var userId = GetUserId();
        var zadanie = await _context.Zadania
            .Include(z => z.Projekt)
            .FirstOrDefaultAsync(z => z.Id == id);

        if (zadanie == null)
        {
            return NotFound();
        }

        if (!CanUseTask(zadanie, userId))
        {
            return Forbid();
        }

        return Ok(ToDto(zadanie));
    }

    [HttpPost]
    public async Task<ActionResult<ZadanieDto>> Create(ZadanieCreateDto dto)
    {
        var userId = GetUserId();

        var projekt = await _context.Projekty
            .Include(p => p.Zadania)
            .FirstOrDefaultAsync(p => p.Id == dto.ProjektId);

        if (projekt == null)
        {
            return BadRequest("Projekt o podanym ID nie istnieje.");
        }

        var userHasProjectAccess = projekt.OwnerId == userId || projekt.Zadania.Any(z => z.AssignedUserId == userId);
        if (!userHasProjectAccess)
        {
            return Forbid();
        }

        if (!string.IsNullOrWhiteSpace(dto.AssignedUserId))
        {
            var assignedUserExists = await _context.Users.AnyAsync(u => u.Id == dto.AssignedUserId);
            if (!assignedUserExists)
            {
                return BadRequest("Przypisany użytkownik nie istnieje.");
            }
        }

        var zadanie = new Zadanie
        {
            Tytul = dto.Tytul,
            Opis = dto.Opis,
            ProjektId = dto.ProjektId,
            AssignedUserId = dto.AssignedUserId
        };

        _context.Zadania.Add(zadanie);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = zadanie.Id }, ToDto(zadanie));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ZadanieUpdateDto dto)
    {
        var userId = GetUserId();
        var zadanie = await _context.Zadania
            .Include(z => z.Projekt)
            .FirstOrDefaultAsync(z => z.Id == id);

        if (zadanie == null)
        {
            return NotFound();
        }

        if (!CanUseTask(zadanie, userId))
        {
            return Forbid();
        }

        if (!string.IsNullOrWhiteSpace(dto.AssignedUserId))
        {
            var assignedUserExists = await _context.Users.AnyAsync(u => u.Id == dto.AssignedUserId);
            if (!assignedUserExists)
            {
                return BadRequest("Przypisany użytkownik nie istnieje.");
            }
        }

        zadanie.Tytul = dto.Tytul;
        zadanie.Opis = dto.Opis;
        zadanie.CzyWykonane = dto.CzyWykonane;
        zadanie.AssignedUserId = dto.AssignedUserId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var zadanie = await _context.Zadania
            .Include(z => z.Projekt)
            .FirstOrDefaultAsync(z => z.Id == id);

        if (zadanie == null)
        {
            return NotFound();
        }

        if (!CanUseTask(zadanie, userId))
        {
            return Forbid();
        }

        _context.Zadania.Remove(zadanie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ZadanieDto ToDto(Zadanie zadanie)
    {
        return new ZadanieDto
        {
            Id = zadanie.Id,
            Tytul = zadanie.Tytul,
            Opis = zadanie.Opis,
            CzyWykonane = zadanie.CzyWykonane,
            DataUtworzenia = zadanie.DataUtworzenia,
            ProjektId = zadanie.ProjektId,
            AssignedUserId = zadanie.AssignedUserId
        };
    }

    private static bool CanUseTask(Zadanie zadanie, string userId)
    {
        return zadanie.AssignedUserId == userId || zadanie.Projekt?.OwnerId == userId;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }
}
