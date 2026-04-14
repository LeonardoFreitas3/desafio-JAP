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

    /// <summary>
    /// Obtém a lista de todos os veículos registados no sistema.
    /// </summary>
    /// <returns>Lista de veículos</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var veiculos = await _service.GetAllAsync();
        return Ok(veiculos);
    }

    /// <summary>
    /// Obtém os dados de um veículo específico através do seu identificador.
    /// </summary>
    /// <param name="id">Identificador do veículo</param>
    /// <returns>Veículo correspondente ou NotFound caso não exista</returns>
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

    /// <summary>
    /// Verifica a disponibilidade de um veículo num determinado intervalo de datas.
    /// </summary>
    /// <param name="veiculoId">Identificador do veículo</param>
    /// <param name="inicio">Data de início do período</param>
    /// <param name="fim">Data de fim do período</param>
    /// <returns>Estado de disponibilidade do veículo no período indicado</returns>
    [HttpGet("disponibilidade")]
    public async Task<IActionResult> CheckAvailability(
        [FromQuery] int veiculoId,
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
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

    /// <summary>
    /// Obtém a lista de veículos disponíveis num determinado intervalo de datas.
    /// </summary>
    /// <param name="inicio">Data de início do período</param>
    /// <param name="fim">Data de fim do período</param>
    /// <returns>Lista de veículos disponíveis</returns>
    [HttpGet("disponiveis")]
    public async Task<IActionResult> GetAvailable(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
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

    /// <summary>
    /// Cria um novo veículo no sistema.
    /// Valida a existência de duplicados (ex: matrícula).
    /// </summary>
    /// <param name="dto">Dados do veículo</param>
    /// <returns>Veículo criado</returns>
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

    /// <summary>
    /// Atualiza os dados de um veículo existente.
    /// </summary>
    /// <param name="id">Identificador do veículo</param>
    /// <param name="dto">Novos dados do veículo</param>
    /// <returns>NoContent se atualizado com sucesso ou NotFound se não existir</returns>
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

    /// <summary>
    /// Remove um veículo do sistema.
    /// </summary>
    /// <param name="id">Identificador do veículo</param>
    /// <returns>NoContent se removido com sucesso ou NotFound se não existir</returns>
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