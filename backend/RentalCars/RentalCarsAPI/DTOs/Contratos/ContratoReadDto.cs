namespace RentalCarsAPI.DTOs.Contratos;

public class ContratoReadDto
{
    public int Id { get; set; }
    public int VeiculoId { get; set; }
    public string VeiculoNome { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public int ClienteId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int QuilometragemInicial { get; set; }
    public decimal ValorTotal { get; set; }
}