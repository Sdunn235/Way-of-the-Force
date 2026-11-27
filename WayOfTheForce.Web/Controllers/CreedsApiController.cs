using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WayOfTheForce.Web.Data;
using WayOfTheForce.Web.Dtos;
using WayOfTheForce.Web.Models;

namespace WayOfTheForce.Web.Controllers;

// The same creeds as /Creeds, answered in JSON for programs.
// Writes are for Keepers; the two GETs open themselves up with [AllowAnonymous].
[ApiController]
[Route("api/creeds")]
[Authorize(Roles = "Keeper")]
public class CreedsApiController : ControllerBase
{
    private readonly WayOfTheForceContext _context;

    public CreedsApiController(WayOfTheForceContext context)
    {
        _context = context;
    }

    // GET /api/creeds — every creed, with a count of its holocrons.
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<CreedDto>>> GetAll()
    {
        var creeds = await _context.Creeds
            .Include(c => c.Holocrons)
            .ToListAsync();
        return creeds.Select(ToDto).ToList();
    }

    // GET /api/creeds/1 — one creed and its holocrons, or a JSON 404.
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<CreedDetailsDto>> GetOne(int id)
    {
        var creed = await _context.Creeds
            .Include(c => c.Holocrons)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (creed == null)
        {
            return NotFound();
        }
        return ToDetailsDto(creed);
    }

    private static CreedDto ToDto(Creeds creed) => new CreedDto
    {
        Id = creed.Id,
        CreedName = creed.CreedName,
        Creed = creed.Creed,
        Homeworld = creed.Homeworld,
        Affinity = creed.Affinity,
        IsFriendly = creed.IsFriendly,
        HolocronCount = creed.Holocrons.Count
    };

    private static CreedDetailsDto ToDetailsDto(Creeds creed) => new CreedDetailsDto
    {
        Id = creed.Id,
        CreedName = creed.CreedName,
        Creed = creed.Creed,
        Homeworld = creed.Homeworld,
        Affinity = creed.Affinity,
        IsFriendly = creed.IsFriendly,
        Holocrons = creed.Holocrons.Select(h => new HolocronDto
        {
            Id = h.Id,
            Title = h.Title,
            Author = h.Author,
            WhenRecorded = h.WhenRecorded,
            Era = h.Era.ToString(),
            FoundLocation = h.FoundLocation,
            CreedId = h.CreedId
        }).ToList()
    };
}