using WayOfTheForce.Web.Models;

namespace WayOfTheForce.Web.ViewModels;

// What the list page needs: this page's creeds, where it is in the list, plus
// the search that found them, so the form can show what was typed.
public class CreedListViewModel
{
    public List<Creeds> Creeds { get; set; } = new();
    public string? Search { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}