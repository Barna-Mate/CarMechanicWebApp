using System.ComponentModel.DataAnnotations;
using Mechanic.Shared.Enums;

namespace Mechanic.Shared.Contracts;

public class WorkDto
{
    public int Id { get; init; }
    public int ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public string LicensePlate { get; init; } = string.Empty;
    public int ProductionDate { get; init; }
    public WorkCategories WorkCategory { get; init; }
    public string ShortDescription { get; init; } = string.Empty;
    public int Severity { get; init; }
    public string? RepairLog { get; init; }
    public ProgressValues Progress { get; init; }
    public double EstimatedHours { get; init; }
}

public class CreateWorkRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Ügyfél kiválasztása kötelező.")]
    public int ClientId { get; set; }

    [Required(ErrorMessage = "A rendszám megadása kötelező.")]
    [RegularExpression(@"^[A-Z]{3}-\d{3}$", ErrorMessage = "A rendszám formátuma XXX-YYY legyen (pl. ABC-123).")]
    public string LicensePlate { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "A gyártási év nem lehet 1900-nál kisebb.")]
    public int ProductionDate { get; set; } = 2015;

    [EnumDataType(typeof(WorkCategories))]
    public WorkCategories WorkCategory { get; set; } = WorkCategories.Karosszeria;

    [Required(ErrorMessage = "A hiba rövid leírása kötelező.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "A leírás nem lehet üres vagy csak szóköz.")]
    [MaxLength(2000)]
    public string ShortDescription { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "A hiba súlyossága 1 és 10 közé essen.")]
    public int Severity { get; set; } = 1;
}

public class UpdateWorkRequest : CreateWorkRequest, IValidatableObject
{
    [EnumDataType(typeof(ProgressValues))]
    public ProgressValues Progress { get; set; } = ProgressValues.FelvettMunka;

    [MaxLength(2000)]
    public string? RepairLog { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Progress == ProgressValues.Befejezett && string.IsNullOrWhiteSpace(RepairLog))
        {
            yield return new ValidationResult(
                "Befejezett állapothoz a javítási napló kitöltése kötelező.",
                [nameof(RepairLog)]);
        }
    }
}