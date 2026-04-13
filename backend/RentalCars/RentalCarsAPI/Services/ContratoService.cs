using Microsoft.EntityFrameworkCore;
using RentalCarsAPI.Data;
using RentalCarsAPI.DTOs.Contratos;
using RentalCarsAPI.Models;

namespace RentalCarsAPI.Services;

public class ContratoService
{
    private readonly AppDbContext _context;

    public ContratoService(AppDbContext context)
    {
        _context = context;
    }

    // Return all contracts with vehicle and customer readable information.
    public async Task<List<ContratoReadDto>> GetAllAsync()
    {
        var contratos = await _context.Contratos
            .Include(c => c.Veiculo)
            .Include(c => c.Cliente)
            .OrderByDescending(c => c.DataInicio)
            .ToListAsync();

        return contratos.Select(MapToReadDto).ToList();
    }

    // Return a single contract by id.
    public async Task<ContratoReadDto?> GetByIdAsync(int id)
    {
        var contrato = await _context.Contratos
            .Include(c => c.Veiculo)
            .Include(c => c.Cliente)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contrato is null)
        {
            return null;
        }

        return MapToReadDto(contrato);
    }

    // Create a contract with business validations.
    public async Task<ContratoReadDto> CreateAsync(ContratoCreateDto dto)
    {
        if (dto.DataFim <= dto.DataInicio)
        {
            throw new InvalidOperationException("End date must be later than start date.");
        }

        if (dto.QuilometragemInicial < 0)
        {
            throw new InvalidOperationException("Initial mileage cannot be negative.");
        }

        var veiculo = await _context.Veiculos.FirstOrDefaultAsync(v => v.Id == dto.VeiculoId);
        if (veiculo is null)
        {
            throw new InvalidOperationException("Vehicle not found.");
        }

        var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == dto.ClienteId);
        if (cliente is null)
        {
            throw new InvalidOperationException("Customer not found.");
        }

        // Check vehicle availability in the requested period.
        var hasConflict = await _context.Contratos.AnyAsync(c =>
            c.VeiculoId == dto.VeiculoId &&
            dto.DataInicio < c.DataFim &&
            dto.DataFim > c.DataInicio);

        if (hasConflict)
        {
            throw new InvalidOperationException("The selected vehicle is not available for the given period.");
        }

        // Calculate contract total based on daily rate and duration.
        var totalDays = (int)Math.Ceiling((dto.DataFim - dto.DataInicio).TotalDays);
        if (totalDays < 1)
        {
            totalDays = 1;
        }

        var valorTotal = totalDays * veiculo.TarifaDiaria;

        var contrato = new Contrato
        {
            VeiculoId = dto.VeiculoId,
            ClienteId = dto.ClienteId,
            DataInicio = dto.DataInicio,
            DataFim = dto.DataFim,
            QuilometragemInicial = dto.QuilometragemInicial,
            ValorTotal = valorTotal
        };

        _context.Contratos.Add(contrato);
        await _context.SaveChangesAsync();

        // Reload the saved contract including related data.
        var savedContrato = await _context.Contratos
            .Include(c => c.Veiculo)
            .Include(c => c.Cliente)
            .FirstAsync(c => c.Id == contrato.Id);

        return MapToReadDto(savedContrato);
    }

    // Map entity to read DTO.
    private static ContratoReadDto MapToReadDto(Contrato contrato)
    {
        return new ContratoReadDto
        {
            Id = contrato.Id,
            VeiculoId = contrato.VeiculoId,
            VeiculoNome = contrato.Veiculo is null
                ? string.Empty
                : $"{contrato.Veiculo.Marca} {contrato.Veiculo.Modelo}",
            Matricula = contrato.Veiculo?.Matricula ?? string.Empty,
            ClienteId = contrato.ClienteId,
            ClienteNome = contrato.Cliente?.NomeCompleto ?? string.Empty,
            DataInicio = contrato.DataInicio,
            DataFim = contrato.DataFim,
            QuilometragemInicial = contrato.QuilometragemInicial,
            ValorTotal = contrato.ValorTotal
        };
    }
}