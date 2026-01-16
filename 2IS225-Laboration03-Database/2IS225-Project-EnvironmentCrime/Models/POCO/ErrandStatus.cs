using System.ComponentModel.DataAnnotations;

namespace _2IS225_Project_EnvironmentCrime.Models;

public class ErrandStatus
{
    [Key]
    public string StatusId { get; set; }
    public string StatusName { get; set; }
}
