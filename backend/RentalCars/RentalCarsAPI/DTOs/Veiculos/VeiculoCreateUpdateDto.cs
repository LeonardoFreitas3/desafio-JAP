using System.ComponentModel.DataAnnotations;

namespace RentalCarsAPI.DTOs.Veiculos;

public class VeiculoCreateUpdateDto
{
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
    [RegularExpression("^(Disponivel|Alugado)$", ErrorMessage = "Estado must be Disponivel or Alugado.")]
    public string Estado { get; set; } = "Disponivel";
}