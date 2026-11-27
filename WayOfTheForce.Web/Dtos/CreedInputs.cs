using System.ComponentModel.DataAnnotations;

namespace WayOfTheForce.Web.Dtos;

// What a POST may send. No Id (the database assigns it), no holocrons,
// no TotalHolocrons. Same rules as the Creeds model.
public class CreedInput
{
    [Required(ErrorMessage = "Every creed needs a name.")]
    [StringLength(50, MinimumLength = 2)]
    public string CreedName { get; set; } = "";

    [Required(ErrorMessage = "Every creed needs its beliefs.")]
    [StringLength(100)]
    public string Creed { get; set; } = "";

    [StringLength(50)]
    public string? Homeworld { get; set; }

    [Range(-100, 100, ErrorMessage = "Force Affinity runs from {1} (dark) to {2} (light).")]
    public int Affinity { get; set; }

    public bool IsFriendly { get; set; }
}