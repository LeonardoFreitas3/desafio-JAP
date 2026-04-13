using Microsoft.AspNetCore.Mvc;
using RentalCarsAPI.DTOs.Veiculos;
using RentalCarsAPI.Services;

namespace RentalCarsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeiculosController : ControllerBase
{
    private readonly VeiculoService _service;

    public VeiculosController(VeiculoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var veiculos = await _service.GetAllAsync();
        return Ok(veiculos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var veiculo = await _service.GetByIdAsync(id);
        if (veiculo is null)
        {
            return NotFound(new { message = "Vehicle not found." });
        }

        return Ok(veiculo);
    }

    [HttpGet("disponibilidade")]
    public async Task<IActionResult> CheckAvailability([FromQuery] int veiculoId, [FromQuery] DateTime inicio, [FromQuery] DateTime fim)
    {
        try
        {
            var disponivel = await _service.IsDisponivelAsync(veiculoId, inicio, fim);

            return Ok(new VeiculoDisponibilidadeDto
            {
                VeiculoId = veiculoId,
                Disponivel = disponivel,
                DataInicio = inicio,
                DataFim = fim
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("disponiveis")]
    public async Task<IActionResult> GetAvailable([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
    {
        try
        {
            var veiculos = await _service.GetDisponiveisAsync(inicio, fim);
            return Ok(veiculos);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] VeiculoCreateUpdateDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] VeiculoCreateUpdateDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound(new { message = "Vehicle not found." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = "Vehicle not found." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}