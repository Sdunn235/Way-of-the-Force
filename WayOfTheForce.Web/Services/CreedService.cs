using Microsoft.EntityFrameworkCore;
using WayOfTheForce.Web.Data;
using WayOfTheForce.Web.ViewModels;

namespace WayOfTheForce.Web.Services;

// The list query the Creeds page needs. It asks for the context in its
// constructor, the same way the controller always did.
public class CreedService : ICreedService
{
    private const int PageSize = 3;   // 8 creeds → 3 pages

    private readonly WayOfTheForceContext _context;

    public CreedService(WayOfTheForceContext context)
    {
        _context = context;
    }

    public CreedListViewModel GetList(string? search, string? status, int page)
    {
        // Nothing runs yet: this builds the query, and each Where adds to it.
        // Include loads the Holocrons in the same query so each card can show its count.
        var creeds = _context.Creeds
            .Include(c => c.Holocrons)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            // Homeworld is nullable: a creed can have no known homeworld.
            creeds = creeds.Where(c => c.CreedName.Contains(search)
                                    || c.Creed.Contains(search)
                                    || (c.Homeworld != null && c.Homeworld.Contains(search)));
        }

        // The dropdown sends a word; IsFriendly is a bool. The if turns one into the other.
        if (status == "friendly")
        {
            creeds = creeds.Where(c => c.IsFriendly);
        }
        else if (status == "hostile")
        {
            creeds = creeds.Where(c => !c.IsFriendly);
        }

        // Count what matched, before cutting it down to one page.
        var total = creeds.Count();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));

        // Anyone can type a page number; a negative Skip is an error on SQL Server.
        page = Math.Clamp(page, 1, totalPages);

        return new CreedListViewModel
        {
            // Sort before you cut, or a creed can land on two pages or none.
            Creeds = creeds
                .OrderBy(c => c.CreedName)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList(),
            Search = search,
            Status = status,
            Page = page,
            TotalPages = totalPages,
            TotalCount = total
        };
    }
}