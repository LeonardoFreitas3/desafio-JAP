using Microsoft.EntityFrameworkCore;
using RentalCarsAPI.Models;

namespace RentalCarsAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Contrato> Contratos => Set<Contrato>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Vehicle configuration.
        modelBuilder.Entity<Veiculo>(entity =>
        {
            entity.HasKey(v => v.Id);

            entity.Property(v => v.Marca)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(v => v.Modelo)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(v => v.Matricula)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(v => v.TipoCombustivel)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(v => v.Estado)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(v => v.TarifaDiaria)
                .HasColumnType("decimal(18,2)");

            entity.HasIndex(v => v.Matricula)
                .IsUnique();
        });

        // Customer configuration.
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.NomeCompleto)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(c => c.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(c => c.Telefone)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(c => c.CartaConducao)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(c => c.Email)
                .IsUnique();

            entity.HasIndex(c => c.CartaConducao)
                .IsUnique();
        });

        // Contract configuration.
        modelBuilder.Entity<Contrato>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.ValorTotal)
                .HasColumnType("decimal(18,2)");

            entity.HasOne(c => c.Veiculo)
                .WithMany(v => v.Contratos)
                .HasForeignKey(c => c.VeiculoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Cliente)
                .WithMany(c => c.Contratos)
                .HasForeignKey(c => c.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}