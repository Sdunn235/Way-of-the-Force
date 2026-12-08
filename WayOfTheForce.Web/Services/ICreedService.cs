using WayOfTheForce.Web.ViewModels;

namespace WayOfTheForce.Web.Services;

// What the Creeds pages can ask of the archive. The controller depends on
// this, not on the class underneath it.
public interface ICreedService
{
    CreedListViewModel GetList(string? search, string? status, int page);
}