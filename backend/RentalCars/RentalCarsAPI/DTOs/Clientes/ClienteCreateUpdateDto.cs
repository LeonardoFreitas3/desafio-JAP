using System.ComponentModel.DataAnnotations;

namespace RentalCarsAPI.DTOs.Clientes;

public class ClienteCreateUpdateDto
{
    [Required]
    [StringLength(150)]
    public string NomeCompleto { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Telefone { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string CartaConducao { get; set; } = string.Empty;
}