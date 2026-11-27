namespace WayOfTheForce.Web.Dtos;

// A holocron as the API shows it. CreedId is a plain number, not a Creed
// object, so the JSON can't loop back to the creed it's inside.
public class HolocronDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int WhenRecorded { get; set; }
    public string Era { get; set; } = "";          // "BBY", not 0
    public string? FoundLocation { get; set; }
    public int CreedId { get; set; }
}