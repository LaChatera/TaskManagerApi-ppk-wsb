using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs.Projekty;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers;

[ApiController]
[Authorize]
[Route("api/projekty")]
public class ProjektyController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProjektyController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjektDto>>> GetAll()
    {
        var userId = GetUserId();

        var projekty = await _context.Projekty
            .Include(p => p.Zadania)
            .Where(p => p.OwnerId == userId || p.Zadania.Any(z => z.AssignedUserId == userId))
            .Select(p => new ProjektDto
            {
                Id = p.Id,
                Nazwa = p.Nazwa,
                Opis = p.Opis,
                DataUtworzenia = p.DataUtworzenia,
                OwnerId = p.OwnerId,
                LiczbaZadan = p.Zadania.Count
            })
            .ToListAsync();

        return Ok(projekty);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjektDto>> GetById(int id)
    {
        var userId = GetUserId();

        var projekt = await _context.Projekty
            .Include(p => p.Zadania)
            .Where(p => p.Id == id && (p.OwnerId == userId || p.Zadania.Any(z => z.AssignedUserId == userId)))
            .Select(p => new ProjektDto
            {
                Id = p.Id,
                Nazwa = p.Nazwa,
                Opis = p.Opis,
                DataUtworzenia = p.DataUtworzenia,
                OwnerId = p.OwnerId,
                LiczbaZadan = p.Zadania.Count
            })
            .FirstOrDefaultAsync();

        if (projekt == null)
        {
            return NotFound();
        }

        return Ok(projekt);
    }

    [HttpPost]
    public async Task<ActionResult<ProjektDto>> Create(ProjektCreateDto dto)
    {
        var userId = GetUserId();

        var projekt = new Projekt
        {
            Nazwa = dto.Nazwa,
            Opis = dto.Opis,
            OwnerId = userId
        };

        _context.Projekty.Add(projekt);
        await _context.SaveChangesAsync();

        var result = new ProjektDto
        {
            Id = projekt.Id,
            Nazwa = projekt.Nazwa,
            Opis = projekt.Opis,
            DataUtworzenia = projekt.DataUtworzenia,
            OwnerId = projekt.OwnerId,
            LiczbaZadan = 0
        };

        return CreatedAtAction(nameof(GetById), new { id = projekt.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProjektUpdateDto dto)
    {
        var userId = GetUserId();
        var projekt = await _context.Projekty.FirstOrDefaultAsync(p => p.Id == id);

        if (projekt == null)
        {
            return NotFound();
        }

        if (projekt.OwnerId != userId)
        {
            return Forbid();
        }

        projekt.Nazwa = dto.Nazwa;
        projekt.Opis = dto.Opis;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var projekt = await _context.Projekty.FirstOrDefaultAsync(p => p.Id == id);

        if (projekt == null)
        {
            return NotFound();
        }

        if (projekt.OwnerId != userId)
        {
            return Forbid();
        }

        _context.Projekty.Remove(projekt);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }
}
