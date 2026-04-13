using System.ComponentModel.DataAnnotations;

namespace RentalCarsAPI.Models;

public class Veiculo
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Marca { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Modelo { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Matricula { get; set; } = string.Empty;

    [Range(1980, 2100)]
    public int Ano { get; set; }

    [Required]
    [StringLength(30)]
    public string TipoCombustivel { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999")]
    public decimal TarifaDiaria { get; set; }

    [Required]
    [StringLength(20)]
    public string Estado { get; set; } = "Disponivel";

    // Navigation property for related contracts.
    public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
}