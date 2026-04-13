using Microsoft.EntityFrameworkCore;
using RentalCarsAPI.Data;
using RentalCarsAPI.Models;
using RentalCarsAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// SERVICES CONFIGURATION
// =====================================

// Add controllers (API endpoints)
builder.Services.AddControllers();

// Add Swagger (API documentation)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS for Vue frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Vue default port
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configure DbContext with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services
builder.Services.AddScoped<VeiculoService>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<ContratoService>();

var app = builder.Build();

// =====================================
// MIDDLEWARE PIPELINE
// =====================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable CORS
app.UseCors("FrontendPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// =====================================
// DATABASE MIGRATION + SEEDING
// =====================================

// Create a scope to access services
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Apply migrations automatically
    context.Database.Migrate();

    // =====================================
    // DUMMY DATA SEEDING
    // =====================================

    // Seed vehicles if empty
    if (!context.Veiculos.Any())
    {
        context.Veiculos.AddRange(
            new Veiculo
            {
                Marca = "Toyota",
                Modelo = "Corolla",
                Matricula = "AA-11-BB",
                Ano = 2022,
                TipoCombustivel = "Gasolina",
                TarifaDiaria = 45,
                Estado = "Disponivel"
            },
            new Veiculo
            {
                Marca = "BMW",
                Modelo = "320d",
                Matricula = "CC-22-DD",
                Ano = 2021,
                TipoCombustivel = "Diesel",
                TarifaDiaria = 70,
                Estado = "Disponivel"
            },
            new Veiculo
            {
                Marca = "Tesla",
                Modelo = "Model 3",
                Matricula = "EE-33-FF",
                Ano = 2023,
                TipoCombustivel = "Eletrico",
                TarifaDiaria = 95,
                Estado = "Disponivel"
            }
        );

        context.SaveChanges();
    }

    // Seed clients if empty
    if (!context.Clientes.Any())
    {
        context.Clientes.AddRange(
            new Cliente
            {
                NomeCompleto = "João Silva",
                Email = "joao.silva@example.com",
                Telefone = "912345678",
                CartaConducao = "LIC-001"
            },
            new Cliente
            {
                NomeCompleto = "Maria Costa",
                Email = "maria.costa@example.com",
                Telefone = "913456789",
                CartaConducao = "LIC-002"
            },
            new Cliente
            {
                NomeCompleto = "Pedro Santos",
                Email = "pedro.santos@example.com",
                Telefone = "914567890",
                CartaConducao = "LIC-003"
            }
        );

        context.SaveChanges();
    }

    // Seed contracts if empty
    if (!context.Contratos.Any())
    {
        var veiculo = context.Veiculos.FirstOrDefault(v => v.Matricula == "AA-11-BB");
        var cliente = context.Clientes.FirstOrDefault(c => c.Email == "joao.silva@example.com");

        if (veiculo != null && cliente != null)
        {
            context.Contratos.Add(
                new Contrato
                {
                    VeiculoId = veiculo.Id,
                    ClienteId = cliente.Id,
                    DataInicio = DateTime.UtcNow.Date.AddDays(1),
                    DataFim = DateTime.UtcNow.Date.AddDays(4),
                    QuilometragemInicial = 12000,
                    ValorTotal = 3 * veiculo.TarifaDiaria
                }
            );

            context.SaveChanges();
        }
    }
}

// =====================================
// START APPLICATION
// =====================================

app.Run();