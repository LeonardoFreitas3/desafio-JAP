using System.ComponentModel.DataAnnotations;

namespace RentalCarsAPI.DTOs.Contratos;

public class ContratoCreateDto
{
    [Required]
    public int VeiculoId { get; set; }

    [Required]
    public int ClienteId { get; set; }

    [Required]
    public DateTime DataInicio { get; set; }

    [Required]
    public DateTime DataFim { get; set; }

    [Range(0, int.MaxValue)]
    public int QuilometragemInicial { get; set; }
}