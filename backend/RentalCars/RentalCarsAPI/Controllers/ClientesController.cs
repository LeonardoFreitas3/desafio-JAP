using Microsoft.AspNetCore.Mvc;
using RentalCarsAPI.DTOs.Clientes;
using RentalCarsAPI.Services;

namespace RentalCarsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _service;

    public ClientesController(ClienteService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtém a lista de todos os clientes registados no sistema.
    /// </summary>
    /// <returns>Lista de clientes</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var clientes = await _service.GetAllAsync();
        return Ok(clientes);
    }

    /// <summary>
    /// Obtém os dados de um cliente específico através do seu identificador.
    /// </summary>
    /// <param name="id">Identificador do cliente</param>
    /// <returns>Cliente correspondente ou NotFound caso não exista</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cliente = await _service.GetByIdAsync(id);
        if (cliente is null)
        {
            return NotFound(new { message = "Customer not found." });
        }

        return Ok(cliente);
    }

    /// <summary>
    /// Cria um novo cliente no sistema.
    /// Valida possíveis duplicações (email ou carta de condução).
    /// </summary>
    /// <param name="dto">Dados do cliente</param>
    /// <returns>Cliente criado</returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ClienteCreateUpdateDto dto)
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
    /// Atualiza os dados de um cliente existente.
    /// </summary>
    /// <param name="id">Identificador do cliente</param>
    /// <param name="dto">Novos dados do cliente</param>
    /// <returns>NoContent se atualizado com sucesso ou NotFound se não existir</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClienteCreateUpdateDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound(new { message = "Customer not found." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Remove um cliente do sistema.
    /// </summary>
    /// <param name="id">Identificador do cliente</param>
    /// <returns>NoContent se removido com sucesso ou NotFound se não existir</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = "Customer not found." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}