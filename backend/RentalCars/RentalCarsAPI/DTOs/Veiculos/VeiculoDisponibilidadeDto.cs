namespace RentalCarsAPI.DTOs.Veiculos;

public class VeiculoDisponibilidadeDto
{
    public int VeiculoId { get; set; }
    public bool Disponivel { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
}