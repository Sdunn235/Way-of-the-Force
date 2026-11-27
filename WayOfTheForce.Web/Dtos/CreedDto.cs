namespace WayOfTheForce.Web.Dtos;

// A creed in the list. A count of its holocrons, not the holocrons.
public class CreedDto
{
    public int Id { get; set; }
    public string CreedName { get; set; } = "";
    public string Creed { get; set; } = "";
    public string? Homeworld { get; set; }
    public int Affinity { get; set; }
    public bool IsFriendly { get; set; }
    public int HolocronCount { get; set; }
}