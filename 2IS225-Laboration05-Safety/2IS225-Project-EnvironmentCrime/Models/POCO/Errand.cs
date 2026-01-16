using _2IS225_Project_EnvironmentCrime.Validations;
using System.ComponentModel.DataAnnotations;

namespace _2IS225_Project_EnvironmentCrime.Models;

[Serializable]
public class Errand
{
    public int ErrandId { get; set; }
    public string? RefNumber { get; set; }

    [Required(ErrorMessage = "Ange platsen för brottet.")]
    [StringLength(100, ErrorMessage = "Platsen får ej överskrida 100 tecken")]
    public string? Place { get; set; }

    [Required(ErrorMessage = "Ange typ av brott.")]
    [StringLength(100, ErrorMessage = "Typ av brott får ej överskrida 100 tecken")]
    public string? TypeOfCrime { get; set; }

    [Required(ErrorMessage = "Ange när brottet skedde.")]
    [ValidDateRange(ErrorMessage = "Ange giltigt  datum.")]
    [DataType(DataType.Date)]
    public DateTime DateOfObservation { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Ange ditt namn.")]
    [StringLength(100, ErrorMessage = "Namn får ej överskrida 100 tecken")]
    public string? InformerName { get; set; }

    [Required(ErrorMessage = "Ange ditt telefonnummer.")]
    // Phone number with with Hyphen: 070-1234567, 073-9876543
    // Phone number without Hyphen: 0701234567, 0739876543
    // Phone number with country code: +4670-1234567
    [RegularExpression(@"^(?:\+46|0)(?:7\d{1}|[1-9]\d{1})-?\d{6,7}$", ErrorMessage = "Ogiltigt telefonnummer.")]
    public string? InformerPhone { get; set; }

    [StringLength(500, ErrorMessage = "Observationen får ej överskrida 500 tecken")]
    public string? Observation { get; set; }

    public string? InvestigatorInfo { get; set; }
    public string? InvestigatorAction { get; set; }
    public string? StatusId { get; set; }
    public string? DepartmentId { get; set; }
    public string? EmployeeId { get; set; }

    // Navigation properties
    public ICollection<Sample>? Samples { get; set; }
    public ICollection<Picture>? Pictures { get; set; }
}
