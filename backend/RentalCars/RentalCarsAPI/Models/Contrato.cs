using System.ComponentModel.DataAnnotations;

namespace RentalCarsAPI.Models;

public class Contrato
{
    public int Id { get; set; }

    [Required]
    public int VeiculoId { get; set; }

    public Veiculo? Veiculo { get; set; }

    [Required]
    public int ClienteId { get; set; }

    public Cliente? Cliente { get; set; }

    [Required]
    public DateTime DataInicio { get; set; }

    [Required]
    public DateTime DataFim { get; set; }

    [Range(0, int.MaxValue)]
    public int QuilometragemInicial { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    public decimal ValorTotal { get; set; }
}