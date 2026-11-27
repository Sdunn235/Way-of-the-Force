namespace WayOfTheForce.Web.Dtos;

// One creed, with its holocrons as HolocronDtos.
public class CreedDetailsDto
{
    public int Id { get; set; }
    public string CreedName { get; set; } = "";
    public string Creed { get; set; } = "";
    public string? Homeworld { get; set; }
    public int Affinity { get; set; }
    public bool IsFriendly { get; set; }
    public List<HolocronDto> Holocrons { get; set; } = new();
}