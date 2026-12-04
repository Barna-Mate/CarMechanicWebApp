using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Mechanic.Shared.Enums;

namespace MechanicAPI.Data.Entities;

public class Work
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int ClientId { get; set; }

    [ForeignKey(nameof(ClientId))]
    public Client? Client { get; set; }

    [Required, MaxLength(7)]
    public string LicensePlate { get; set; } = string.Empty;

    public int ProductionDate { get; set; }

    public WorkCategories WorkCategory { get; set; }

    [Required, MaxLength(2000)]
    public string ShortDescription { get; set; } = string.Empty;

    public int Severity { get; set; }

    [MaxLength(2000)]
    public string? RepairLog { get; set; }

    public ProgressValues Progress { get; set; } = ProgressValues.FelvettMunka;

    public double EstimatedHours { get; set; }
}