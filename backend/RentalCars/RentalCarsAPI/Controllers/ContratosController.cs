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

    // Get all contracts.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var contratos = await _service.GetAllAsync();
        return Ok(contratos);
    }

    // Get a single contract by id.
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

    // Create a new contract.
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