namespace RentalCarsAPI.DTOs.Clientes;

public class ClienteReadDto
{
    public int Id { get; set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string CartaConducao { get; set; } = string.Empty;
}