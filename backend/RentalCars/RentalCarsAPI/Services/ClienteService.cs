using Microsoft.EntityFrameworkCore;
using RentalCarsAPI.Data;
using RentalCarsAPI.DTOs.Clientes;
using RentalCarsAPI.Models;

namespace RentalCarsAPI.Services;

/// <summary>
/// Serviço responsável pela lógica de negócio associada à entidade Cliente.
/// Gere operações de leitura, criação, atualização e remoção,
/// assegurando também validações operacionais relevantes.
/// </summary>
public class ClienteService
{
    private readonly AppDbContext _context;

    public ClienteService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtém a lista de todos os clientes registados no sistema,
    /// ordenada alfabeticamente pelo nome completo.
    /// </summary>
    /// <returns>Lista de clientes em formato de leitura</returns>
    public async Task<List<ClienteReadDto>> GetAllAsync()
    {
        return await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.NomeCompleto)
            .Select(c => MapToReadDto(c))
            .ToListAsync();
    }

    /// <summary>
    /// Obtém os dados de um cliente específico através do seu identificador.
    /// </summary>
    /// <param name="id">Identificador do cliente</param>
    /// <returns>Cliente em formato de leitura ou null caso não exista</returns>
    public async Task<ClienteReadDto?> GetByIdAsync(int id)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return cliente is null ? null : MapToReadDto(cliente);
    }

    /// <summary>
    /// Cria um novo cliente no sistema.
    /// Antes da criação, normaliza os dados relevantes e valida
    /// se já existe outro cliente com o mesmo email ou carta de condução.
    /// </summary>
    /// <param name="dto">Dados de criação do cliente</param>
    /// <returns>Cliente criado em formato de leitura</returns>
    /// <exception cref="InvalidOperationException">
    /// Lançada quando já existe um cliente com o mesmo email
    /// ou com a mesma carta de condução.
    /// </exception>
    public async Task<ClienteReadDto> CreateAsync(ClienteCreateUpdateDto dto)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var normalizedLicense = dto.CartaConducao.Trim().ToUpperInvariant();

        var emailExists = await _context.Clientes.AnyAsync(c => c.Email == normalizedEmail);
        if (emailExists)
        {
            throw new InvalidOperationException("A customer with the same email already exists.");
        }

        var licenseExists = await _context.Clientes.AnyAsync(c => c.CartaConducao == normalizedLicense);
        if (licenseExists)
        {
            throw new InvalidOperationException("A customer with the same driving license already exists.");
        }

        var cliente = new Cliente
        {
            NomeCompleto = dto.NomeCompleto.Trim(),
            Email = normalizedEmail,
            Telefone = dto.Telefone.Trim(),
            CartaConducao = normalizedLicense
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return MapToReadDto(cliente);
    }

    /// <summary>
    /// Atualiza os dados de um cliente existente.
    /// Valida se o cliente existe e garante que o novo email
    /// e a nova carta de condução não entram em conflito com outros registos.
    /// </summary>
    /// <param name="id">Identificador do cliente</param>
    /// <param name="dto">Novos dados do cliente</param>
    /// <returns>
    /// True se o cliente tiver sido atualizado com sucesso;
    /// False se o cliente não existir.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Lançada quando outro cliente já utiliza o mesmo email
    /// ou a mesma carta de condução.
    /// </exception>
    public async Task<bool> UpdateAsync(int id, ClienteCreateUpdateDto dto)
    {
        var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        if (cliente is null)
        {
            return false;
        }

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var normalizedLicense = dto.CartaConducao.Trim().ToUpperInvariant();

        var emailExists = await _context.Clientes
            .AnyAsync(c => c.Id != id && c.Email == normalizedEmail);

        if (emailExists)
        {
            throw new InvalidOperationException("Another customer already uses the same email.");
        }

        var licenseExists = await _context.Clientes
            .AnyAsync(c => c.Id != id && c.CartaConducao == normalizedLicense);

        if (licenseExists)
        {
            throw new InvalidOperationException("Another customer already uses the same driving license.");
        }

        cliente.NomeCompleto = dto.NomeCompleto.Trim();
        cliente.Email = normalizedEmail;
        cliente.Telefone = dto.Telefone.Trim();
        cliente.CartaConducao = normalizedLicense;

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Remove um cliente do sistema.
    /// A remoção só é permitida caso o cliente não tenha contratos associados.
    /// </summary>
    /// <param name="id">Identificador do cliente</param>
    /// <returns>
    /// True se o cliente tiver sido removido com sucesso;
    /// False se o cliente não existir.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Lançada quando o cliente possui contratos associados
    /// e, por isso, não pode ser removido.
    /// </exception>
    public async Task<bool> DeleteAsync(int id)
    {
        var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        if (cliente is null)
        {
            return false;
        }

        var hasContracts = await _context.Contratos.AnyAsync(c => c.ClienteId == id);
        if (hasContracts)
        {
            throw new InvalidOperationException("A customer with contracts cannot be removed.");
        }

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Converte a entidade Cliente para o DTO de leitura.
    /// </summary>
    /// <param name="cliente">Entidade cliente</param>
    /// <returns>DTO de leitura do cliente</returns>
    private static ClienteReadDto MapToReadDto(Cliente cliente)
    {
        return new ClienteReadDto
        {
            Id = cliente.Id,
            NomeCompleto = cliente.NomeCompleto,
            Email = cliente.Email,
            Telefone = cliente.Telefone,
            CartaConducao = cliente.CartaConducao
        };
    }
}