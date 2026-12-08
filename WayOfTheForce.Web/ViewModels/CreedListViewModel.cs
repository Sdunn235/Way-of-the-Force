using WayOfTheForce.Web.Models;

namespace WayOfTheForce.Web.ViewModels;

// What the list page needs: the creeds that matched, plus the search that
// found them, so the form can show what was typed.
public class CreedListViewModel
{
    public List<Creeds> Creeds { get; set; } = new();
    public string? Search { get; set; }
    public string? Status { get; set; }
}