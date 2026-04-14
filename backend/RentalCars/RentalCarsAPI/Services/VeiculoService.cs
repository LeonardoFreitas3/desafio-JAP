using Microsoft.EntityFrameworkCore;
using RentalCarsAPI.Data;
using RentalCarsAPI.DTOs.Veiculos;
using RentalCarsAPI.Models;

namespace RentalCarsAPI.Services;

// Serviço responsável pela gestão dos veículos
public class VeiculoService
{
    private readonly AppDbContext _context;

    // Injeção do contexto da base de dados
    public VeiculoService(AppDbContext context)
    {
        _context = context;
    }

    // Obtém todos os veículos ordenados por marca e modelo
    public async Task<List<VeiculoReadDto>> GetAllAsync()
    {
        await RefreshVehicleStatusesAsync(); // Atualiza estados automaticamente

        return await _context.Veiculos
            .AsNoTracking() // Sem tracking para melhor performance
            .OrderBy(v => v.Marca)
            .ThenBy(v => v.Modelo)
            .Select(v => MapToReadDto(v)) // Mapeia para DTO
            .ToListAsync();
    }

    // Obtém um veículo pelo ID
    public async Task<VeiculoReadDto?> GetByIdAsync(int id)
    {
        await RefreshVehicleStatusesAsync();

        var veiculo = await _context.Veiculos
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);

        return veiculo is null ? null : MapToReadDto(veiculo);
    }

    // Cria um novo veículo
    public async Task<VeiculoReadDto> CreateAsync(VeiculoCreateUpdateDto dto)
    {
        var normalizedPlate = dto.Matricula.Trim().ToUpper(); // Normaliza matrícula

        // Verifica duplicados
        var duplicated = await _context.Veiculos
            .AnyAsync(v => v.Matricula == normalizedPlate);

        if (duplicated)
        {
            throw new InvalidOperationException("A vehicle with the same license plate already exists.");
        }

        // Criação da entidade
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

    // Atualiza um veículo existente
    public async Task<bool> UpdateAsync(int id, VeiculoCreateUpdateDto dto)
    {
        var veiculo = await _context.Veiculos.FirstOrDefaultAsync(v => v.Id == id);
        if (veiculo is null)
        {
            return false;
        }

        var normalizedPlate = dto.Matricula.Trim().ToUpper();

        // Verifica duplicação de matrícula
        var duplicated = await _context.Veiculos
            .AnyAsync(v => v.Id != id && v.Matricula == normalizedPlate);

        if (duplicated)
        {
            throw new InvalidOperationException("Another vehicle already uses the same license plate.");
        }

        // Verifica se há contratos ativos
        var hasActiveContracts = await _context.Contratos.AnyAsync(c =>
            c.VeiculoId == id && c.DataInicio <= DateTime.UtcNow && c.DataFim >= DateTime.UtcNow);

        // Impede marcar como disponível se estiver alugado
        if (hasActiveContracts && dto.Estado == "Disponivel")
        {
            throw new InvalidOperationException("An active contract prevents this vehicle from being marked as available.");
        }

        // Atualiza dados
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

    // Remove um veículo
    public async Task<bool> DeleteAsync(int id)
    {
        var veiculo = await _context.Veiculos.FirstOrDefaultAsync(v => v.Id == id);
        if (veiculo is null)
        {
            return false;
        }

        // Impede remoção se existirem contratos associados
        var hasContracts = await _context.Contratos.AnyAsync(c => c.VeiculoId == id);
        if (hasContracts)
        {
            throw new InvalidOperationException("A vehicle with contracts cannot be removed.");
        }

        _context.Veiculos.Remove(veiculo);
        await _context.SaveChangesAsync();
        return true;
    }

    // Verifica disponibilidade de um veículo num intervalo de datas
    public async Task<bool> IsDisponivelAsync(int veiculoId, DateTime inicio, DateTime fim)
    {
        if (fim <= inicio)
        {
            throw new InvalidOperationException("End date must be later than start date.");
        }

        // Verifica sobreposição de contratos
        return !await _context.Contratos.AnyAsync(c =>
            c.VeiculoId == veiculoId &&
            inicio < c.DataFim &&
            fim > c.DataInicio);
    }

    // Obtém lista de veículos disponíveis num período
    public async Task<List<VeiculoReadDto>> GetDisponiveisAsync(DateTime inicio, DateTime fim)
    {
        if (fim <= inicio)
        {
            throw new InvalidOperationException("End date must be later than start date.");
        }

        // IDs de veículos indisponíveis
        var unavailableIds = await _context.Contratos
            .Where(c => inicio < c.DataFim && fim > c.DataInicio)
            .Select(c => c.VeiculoId)
            .Distinct()
            .ToListAsync();

        // Retorna apenas veículos disponíveis
        return await _context.Veiculos
            .AsNoTracking()
            .Where(v => !unavailableIds.Contains(v.Id))
            .OrderBy(v => v.Marca)
            .ThenBy(v => v.Modelo)
            .Select(v => MapToReadDto(v))
            .ToListAsync();
    }

    // Atualiza automaticamente o estado dos veículos
    public async Task RefreshVehicleStatusesAsync()
    {
        var now = DateTime.UtcNow;

        // Veículos com contratos ativos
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

            // Atualiza estado se necessário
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

    // Converte entidade para DTO de leitura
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