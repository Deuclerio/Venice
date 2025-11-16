# Script para conectar ao SQL Server no Docker

Write-Host "=== Conectar ao SQL Server no Docker ===" -ForegroundColor Cyan
Write-Host ""

# Verificar se o container está rodando
$container = docker ps --filter "name=venice-sqlserver" --format "{{.Names}}"

if ($container -ne "venice-sqlserver") {
    Write-Host "✗ Container sqlserver NÃO está rodando!" -ForegroundColor Red
    Write-Host "Execute: docker compose up -d sqlserver" -ForegroundColor Yellow
    exit 1
}

Write-Host "✓ Container sqlserver está rodando" -ForegroundColor Green
Write-Host ""

# Informações de conexão
Write-Host "Informações de Conexão:" -ForegroundColor Yellow
Write-Host "  Servidor: localhost,1433" -ForegroundColor White
Write-Host "  Usuário: sa" -ForegroundColor White
Write-Host "  Senha: YourStrong@Passw0rd" -ForegroundColor White
Write-Host "  Banco: VeniceOrders" -ForegroundColor White
Write-Host ""

# Testar conexão
Write-Host "Testando conexão..." -ForegroundColor Cyan
$result = docker exec venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -Q "SELECT @@VERSION" 2>&1

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Conexão bem-sucedida!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Versão do SQL Server:" -ForegroundColor Yellow
    $result | Select-String "Microsoft SQL Server" | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
} else {
    Write-Host "✗ Falha na conexão" -ForegroundColor Red
    Write-Host $result -ForegroundColor Red
    exit 1
}

Write-Host ""

# Verificar se o banco existe
Write-Host "Verificando banco de dados VeniceOrders..." -ForegroundColor Cyan
$dbExists = docker exec venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -Q "SELECT name FROM sys.databases WHERE name = 'VeniceOrders'" -h -1 2>&1

if ($dbExists -match "VeniceOrders") {
    Write-Host "✓ Banco VeniceOrders existe" -ForegroundColor Green
    
    # Verificar se a tabela Pedidos existe
    Write-Host ""
    Write-Host "Verificando tabela Pedidos..." -ForegroundColor Cyan
    $tableExists = docker exec venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -d VeniceOrders -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Pedidos'" -h -1 2>&1
    
    if ($tableExists -match "1") {
        Write-Host "✓ Tabela Pedidos existe" -ForegroundColor Green
        
        # Contar registros
        $count = docker exec venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -d VeniceOrders -Q "SELECT COUNT(*) FROM Pedidos" -h -1 2>&1
        if ($count -match "^\s*(\d+)") {
            Write-Host "  Total de pedidos: $($matches[1])" -ForegroundColor White
        }
    } else {
        Write-Host "✗ Tabela Pedidos NÃO existe" -ForegroundColor Red
        Write-Host "  Execute: dotnet ef database update (na pasta src\Venice.Orders.Api)" -ForegroundColor Yellow
    }
} else {
    Write-Host "✗ Banco VeniceOrders NÃO existe" -ForegroundColor Red
    Write-Host "  Execute: dotnet ef database update (na pasta src\Venice.Orders.Api)" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "=== Opções para Conectar ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. Azure Data Studio (Recomendado):" -ForegroundColor Yellow
Write-Host "   - Baixe: https://aka.ms/azuredatastudio" -ForegroundColor White
Write-Host "   - Server: localhost,1433" -ForegroundColor White
Write-Host "   - User: sa" -ForegroundColor White
Write-Host "   - Password: YourStrong@Passw0rd" -ForegroundColor White
Write-Host ""
Write-Host "2. SQL Server Management Studio:" -ForegroundColor Yellow
Write-Host "   - Baixe: https://aka.ms/ssmsfullsetup" -ForegroundColor White
Write-Host "   - Server: localhost,1433" -ForegroundColor White
Write-Host ""
Write-Host "3. Linha de Comando:" -ForegroundColor Yellow
Write-Host "   sqlcmd -S localhost,1433 -U sa -P 'YourStrong@Passw0rd' -d VeniceOrders" -ForegroundColor White
Write-Host ""
Write-Host "4. Via Docker:" -ForegroundColor Yellow
Write-Host "   docker exec -it venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd'" -ForegroundColor White

