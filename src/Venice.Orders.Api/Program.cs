using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Venice.Orders.Application;
using Venice.Orders.Infrastructure;
using Venice.Orders.Infrastructure.Data.SqlServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Venice Orders API",
        Version = "v1",
        Description = "API para gerenciamento de pedidos - Venice Orders"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header usando o esquema Bearer. Exemplo: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "VeniceOrdersSecretKeyForTestingPurposesOnly123456789";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "VeniceOrders";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "VeniceOrders";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();

// Application and Infrastructure
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Database Migration with retry policy
try
{
    await MigrateDatabaseAsync(app);
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "Erro crítico ao inicializar banco de dados. A aplicação continuará, mas algumas funcionalidades podem não funcionar.");
    // Em desenvolvimento, continuamos mesmo com erro de banco
    if (!app.Environment.IsDevelopment())
    {
        throw;
    }
}

async Task MigrateDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var dbContext = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    
    var maxRetries = 10;
    var delay = TimeSpan.FromSeconds(5);
    
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            logger.LogInformation("Tentando executar migrações do banco de dados (tentativa {Attempt}/{MaxRetries})...", i + 1, maxRetries);
            
            // Garante que o banco existe
            await dbContext.Database.EnsureCreatedAsync();
            
            // Aplica as migrations
            await dbContext.Database.MigrateAsync();
            
            logger.LogInformation("Migrações executadas com sucesso!");
            return;
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (i < maxRetries - 1)
        {
            logger.LogWarning("Erro ao conectar ao SQL Server: {Message}. Tentando novamente em {Delay} segundos...", ex.Message, delay.TotalSeconds);
            await Task.Delay(delay);
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 208 || ex.Message.Contains("Invalid object name"))
        {
            // Tabela não existe - tenta criar o banco primeiro
            logger.LogWarning("Banco ou tabela não encontrado. Tentando criar banco de dados...");
            try
            {
                await dbContext.Database.EnsureCreatedAsync();
                logger.LogInformation("Banco de dados criado. Aplicando migrations...");
                await dbContext.Database.MigrateAsync();
                logger.LogInformation("Migrações executadas com sucesso!");
                return;
            }
            catch (Exception createEx)
            {
                logger.LogError(createEx, "Erro ao criar banco de dados automaticamente.");
                if (app.Environment.IsDevelopment())
                {
                    logger.LogWarning("Modo desenvolvimento: continuando mesmo com erro de banco de dados.");
                    logger.LogWarning("Para corrigir, execute: dotnet ef database update (na pasta src/Venice.Orders.Api)");
                    return;
                }
                throw;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao executar migrações do banco de dados: {Message}", ex.Message);
            if (app.Environment.IsDevelopment())
            {
                logger.LogWarning("Modo desenvolvimento: continuando mesmo com erro de banco de dados.");
                logger.LogWarning("Para corrigir, execute: dotnet ef database update (na pasta src/Venice.Orders.Api)");
                return;
            }
            throw;
        }
    }
    
    if (app.Environment.IsDevelopment())
    {
        logger.LogWarning("Não foi possível conectar ao SQL Server após múltiplas tentativas. Continuando em modo desenvolvimento.");
        return;
    }
    
    throw new InvalidOperationException("Não foi possível conectar ao SQL Server após múltiplas tentativas.");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

