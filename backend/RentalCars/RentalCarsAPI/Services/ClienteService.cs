using Microsoft.EntityFrameworkCore;
using RentalCarsAPI.Data;
using RentalCarsAPI.DTOs.Clientes;
using RentalCarsAPI.Models;

namespace RentalCarsAPI.Services;

public class ClienteService
{
    private readonly AppDbContext _context;

    public ClienteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClienteReadDto>> GetAllAsync()
    {
        return await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.NomeCompleto)
            .Select(c => MapToReadDto(c))
            .ToListAsync();
    }

    public async Task<ClienteReadDto?> GetByIdAsync(int id)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return cliente is null ? null : MapToReadDto(cliente);
    }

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