using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Venice.Orders.Infrastructure.Data.SqlServer;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OrdersDbContext>
{
    public OrdersDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<OrdersDbContext>();
        
        // Tenta ler da variável de ambiente primeiro, depois usa valor padrão para desenvolvimento
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__SqlServer")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_CONNECTIONSTRINGS__SQLSERVER")
            ?? "Server=sqlserver;Database=VeniceOrders;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;";
        
        optionsBuilder.UseSqlServer(connectionString);

        return new OrdersDbContext(optionsBuilder.Options);
    }
}

