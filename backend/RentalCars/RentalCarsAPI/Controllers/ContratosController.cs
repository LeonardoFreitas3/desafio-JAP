using Microsoft.AspNetCore.Mvc;
using RentalCarsAPI.DTOs.Contratos;
using RentalCarsAPI.Services;

namespace RentalCarsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContratosController : ControllerBase
{
    private readonly ContratoService _service;

    public ContratosController(ContratoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtém a lista de todos os contratos de aluguer registados no sistema.
    /// </summary>
    /// <returns>Lista de contratos</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var contratos = await _service.GetAllAsync();
        return Ok(contratos);
    }

    /// <summary>
    /// Obtém os dados de um contrato específico através do seu identificador.
    /// </summary>
    /// <param name="id">Identificador do contrato</param>
    /// <returns>Contrato correspondente ou NotFound caso não exista</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var contrato = await _service.GetByIdAsync(id);

        if (contrato is null)
        {
            return NotFound(new { message = "Contract not found." });
        }

        return Ok(contrato);
    }

    /// <summary>
    /// Cria um novo contrato de aluguer.
    /// Valida a disponibilidade do veículo no período indicado e calcula o valor total do contrato.
    /// </summary>
    /// <param name="dto">Dados necessários para criação do contrato</param>
    /// <returns>Contrato criado ou erro caso existam conflitos operacionais</returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ContratoCreateDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}