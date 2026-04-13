namespace RentalCarsAPI.DTOs.Veiculos;

public class VeiculoReadDto
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string TipoCombustivel { get; set; } = string.Empty;
    public decimal TarifaDiaria { get; set; }
    public string Estado { get; set; } = string.Empty;
}