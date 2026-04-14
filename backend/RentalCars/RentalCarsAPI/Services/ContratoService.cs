using Microsoft.EntityFrameworkCore;
using RentalCarsAPI.Data;
using RentalCarsAPI.DTOs.Contratos;
using RentalCarsAPI.Models;

namespace RentalCarsAPI.Services;

/// <summary>
/// Serviço responsável pela lógica de negócio associada à entidade Contrato.
/// Garante validações operacionais, cálculo do valor total e leitura de contratos
/// com informação enriquecida sobre veículo e cliente.
/// </summary>
public class ContratoService
{
    private readonly AppDbContext _context;

    public ContratoService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtém a lista de todos os contratos registados no sistema,
    /// incluindo informação associada ao veículo e ao cliente.
    /// </summary>
    /// <returns>Lista de contratos em formato de leitura</returns>
    public async Task<List<ContratoReadDto>> GetAllAsync()
    {
        var contratos = await _context.Contratos
            .Include(c => c.Veiculo)
            .Include(c => c.Cliente)
            .OrderByDescending(c => c.DataInicio)
            .ToListAsync();

        return contratos.Select(MapToReadDto).ToList();
    }

    /// <summary>
    /// Obtém os dados de um contrato específico através do seu identificador,
    /// incluindo a informação associada ao veículo e ao cliente.
    /// </summary>
    /// <param name="id">Identificador do contrato</param>
    /// <returns>Contrato em formato de leitura ou null caso não exista</returns>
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

    /// <summary>
    /// Cria um novo contrato de aluguer, aplicando as validações
    /// e regras de negócio necessárias.
    /// </summary>
    /// <param name="dto">Dados necessários para criação do contrato</param>
    /// <returns>Contrato criado em formato de leitura</returns>
    /// <exception cref="InvalidOperationException">
    /// Lançada quando:
    /// - a data de fim não é posterior à data de início;
    /// - a quilometragem inicial é negativa;
    /// - o veículo não existe;
    /// - o cliente não existe;
    /// - o veículo não está disponível no período indicado.
    /// </exception>
    public async Task<ContratoReadDto> CreateAsync(ContratoCreateDto dto)
    {
        // Validar se a data de fim é posterior à data de início.
        if (dto.DataFim <= dto.DataInicio)
        {
            throw new InvalidOperationException("End date must be later than start date.");
        }

        // Validar se a quilometragem inicial não é negativa.
        if (dto.QuilometragemInicial < 0)
        {
            throw new InvalidOperationException("Initial mileage cannot be negative.");
        }

        // Confirmar se o veículo indicado existe.
        var veiculo = await _context.Veiculos.FirstOrDefaultAsync(v => v.Id == dto.VeiculoId);
        if (veiculo is null)
        {
            throw new InvalidOperationException("Vehicle not found.");
        }

        // Confirmar se o cliente indicado existe.
        var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == dto.ClienteId);
        if (cliente is null)
        {
            throw new InvalidOperationException("Customer not found.");
        }

        // Verificar se já existe algum contrato que entre em conflito
        // com o período solicitado para o mesmo veículo.
        var hasConflict = await _context.Contratos.AnyAsync(c =>
            c.VeiculoId == dto.VeiculoId &&
            dto.DataInicio < c.DataFim &&
            dto.DataFim > c.DataInicio);

        if (hasConflict)
        {
            throw new InvalidOperationException("The selected vehicle is not available for the given period.");
        }

        // Calcular a duração do contrato em dias.
        // É utilizada a função Ceiling para garantir cobrança por dia completo.
        var totalDays = (int)Math.Ceiling((dto.DataFim - dto.DataInicio).TotalDays);

        // Garantir um mínimo de 1 dia de faturação.
        if (totalDays < 1)
        {
            totalDays = 1;
        }

        // Calcular o valor total do contrato com base na tarifa diária do veículo.
        var valorTotal = totalDays * veiculo.TarifaDiaria;

        // Criar a nova entidade contrato.
        var contrato = new Contrato
        {
            VeiculoId = dto.VeiculoId,
            ClienteId = dto.ClienteId,
            DataInicio = dto.DataInicio,
            DataFim = dto.DataFim,
            QuilometragemInicial = dto.QuilometragemInicial,
            ValorTotal = valorTotal
        };

        // Guardar o contrato na base de dados.
        _context.Contratos.Add(contrato);
        await _context.SaveChangesAsync();

        // Recarregar o contrato com as respetivas relações,
        // para devolver um DTO completo ao frontend.
        var savedContrato = await _context.Contratos
            .Include(c => c.Veiculo)
            .Include(c => c.Cliente)
            .FirstAsync(c => c.Id == contrato.Id);

        return MapToReadDto(savedContrato);
    }

    /// <summary>
    /// Converte a entidade Contrato para o DTO de leitura,
    /// incluindo informação legível sobre veículo e cliente.
    /// </summary>
    /// <param name="contrato">Entidade contrato</param>
    /// <returns>DTO de leitura do contrato</returns>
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