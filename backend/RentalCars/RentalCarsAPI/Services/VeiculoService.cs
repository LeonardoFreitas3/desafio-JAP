using Microsoft.EntityFrameworkCore;
using RentalCarsAPI.Data;
using RentalCarsAPI.DTOs.Veiculos;
using RentalCarsAPI.Models;

namespace RentalCarsAPI.Services;

public class VeiculoService
{
    private readonly AppDbContext _context;

    public VeiculoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VeiculoReadDto>> GetAllAsync()
    {
        await RefreshVehicleStatusesAsync();

        return await _context.Veiculos
            .AsNoTracking()
            .OrderBy(v => v.Marca)
            .ThenBy(v => v.Modelo)
            .Select(v => MapToReadDto(v))
            .ToListAsync();
    }

    public async Task<VeiculoReadDto?> GetByIdAsync(int id)
    {
        await RefreshVehicleStatusesAsync();

        var veiculo = await _context.Veiculos
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);

        return veiculo is null ? null : MapToReadDto(veiculo);
    }

    public async Task<VeiculoReadDto> CreateAsync(VeiculoCreateUpdateDto dto)
    {
        var normalizedPlate = dto.Matricula.Trim().ToUpper();

        var duplicated = await _context.Veiculos
            .AnyAsync(v => v.Matricula == normalizedPlate);

        if (duplicated)
        {
            throw new InvalidOperationException("A vehicle with the same license plate already exists.");
        }

        var veiculo = new Veiculo
        {
            Marca = dto.Marca.Trim(),
            Modelo = dto.Modelo.Trim(),
            Matricula = normalizedPlate,
            Ano = dto.Ano,
            TipoCombustivel = dto.TipoCombustivel.Trim(),
            TarifaDiaria = dto.TarifaDiaria,
            Estado = dto.Estado.Trim()
        };

        _context.Veiculos.Add(veiculo);
        await _context.SaveChangesAsync();

        return MapToReadDto(veiculo);
    }

    public async Task<bool> UpdateAsync(int id, VeiculoCreateUpdateDto dto)
    {
        var veiculo = await _context.Veiculos.FirstOrDefaultAsync(v => v.Id == id);
        if (veiculo is null)
        {
            return false;
        }

        var normalizedPlate = dto.Matricula.Trim().ToUpper();

        var duplicated = await _context.Veiculos
            .AnyAsync(v => v.Id != id && v.Matricula == normalizedPlate);

        if (duplicated)
        {
            throw new InvalidOperationException("Another vehicle already uses the same license plate.");
        }

        var hasActiveContracts = await _context.Contratos.AnyAsync(c =>
            c.VeiculoId == id && c.DataInicio <= DateTime.UtcNow && c.DataFim >= DateTime.UtcNow);

        // Prevent forcing a rented vehicle to become available manually.
        if (hasActiveContracts && dto.Estado == "Disponivel")
        {
            throw new InvalidOperationException("An active contract prevents this vehicle from being marked as available.");
        }

        veiculo.Marca = dto.Marca.Trim();
        veiculo.Modelo = dto.Modelo.Trim();
        veiculo.Matricula = normalizedPlate;
        veiculo.Ano = dto.Ano;
        veiculo.TipoCombustivel = dto.TipoCombustivel.Trim();
        veiculo.TarifaDiaria = dto.TarifaDiaria;
        veiculo.Estado = dto.Estado.Trim();

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var veiculo = await _context.Veiculos.FirstOrDefaultAsync(v => v.Id == id);
        if (veiculo is null)
        {
            return false;
        }

        var hasContracts = await _context.Contratos.AnyAsync(c => c.VeiculoId == id);
        if (hasContracts)
        {
            throw new InvalidOperationException("A vehicle with contracts cannot be removed.");
        }

        _context.Veiculos.Remove(veiculo);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsDisponivelAsync(int veiculoId, DateTime inicio, DateTime fim)
    {
        if (fim <= inicio)
        {
            throw new InvalidOperationException("End date must be later than start date.");
        }

        return !await _context.Contratos.AnyAsync(c =>
            c.VeiculoId == veiculoId &&
            inicio < c.DataFim &&
            fim > c.DataInicio);
    }

    public async Task<List<VeiculoReadDto>> GetDisponiveisAsync(DateTime inicio, DateTime fim)
    {
        if (fim <= inicio)
        {
            throw new InvalidOperationException("End date must be later than start date.");
        }

        var unavailableIds = await _context.Contratos
            .Where(c => inicio < c.DataFim && fim > c.DataInicio)
            .Select(c => c.VeiculoId)
            .Distinct()
            .ToListAsync();

        return await _context.Veiculos
            .AsNoTracking()
            .Where(v => !unavailableIds.Contains(v.Id))
            .OrderBy(v => v.Marca)
            .ThenBy(v => v.Modelo)
            .Select(v => MapToReadDto(v))
            .ToListAsync();
    }

    public async Task RefreshVehicleStatusesAsync()
    {
        var now = DateTime.UtcNow;

        var activeVehicleIds = await _context.Contratos
            .Where(c => c.DataInicio <= now && c.DataFim >= now)
            .Select(c => c.VeiculoId)
            .Distinct()
            .ToListAsync();

        var allVehicles = await _context.Veiculos.ToListAsync();
        var hasChanges = false;

        foreach (var vehicle in allVehicles)
        {
            var newStatus = activeVehicleIds.Contains(vehicle.Id) ? "Alugado" : "Disponivel";

            if (vehicle.Estado != newStatus)
            {
                vehicle.Estado = newStatus;
                hasChanges = true;
            }
        }

        if (hasChanges)
        {
            await _context.SaveChangesAsync();
        }
    }

    private static VeiculoReadDto MapToReadDto(Veiculo veiculo)
    {
        return new VeiculoReadDto
        {
            Id = veiculo.Id,
            Marca = veiculo.Marca,
            Modelo = veiculo.Modelo,
            Matricula = veiculo.Matricula,
            Ano = veiculo.Ano,
            TipoCombustivel = veiculo.TipoCombustivel,
            TarifaDiaria = veiculo.TarifaDiaria,
            Estado = veiculo.Estado
        };
    }
}