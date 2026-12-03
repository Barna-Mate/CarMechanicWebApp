using System.ComponentModel.DataAnnotations;

namespace Mechanic.Shared.Contracts;

public class ClientDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}

public class UpsertClientRequest
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "A név nem lehet üres vagy csak szóköz.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A lakcím megadása kötelező.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "A lakcím nem lehet üres vagy csak szóköz.")]
    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Az email cím megadása kötelező.")]
    [EmailAddress(ErrorMessage = "Érvénytelen email formátum.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
}