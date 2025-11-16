# Script para aplicar migrations no banco de dados

Write-Host "=== Aplicar Migrations ao Banco de Dados ===" -ForegroundColor Cyan
Write-Host ""

# Verificar se está na pasta correta
$currentPath = Get-Location
$expectedPath = Join-Path $PSScriptRoot "..\src\Venice.Orders.Api"

if ($currentPath -ne $expectedPath) {
    Write-Host "Navegando para a pasta correta..." -ForegroundColor Yellow
    Set-Location $expectedPath
}

Write-Host "Pasta atual: $(Get-Location)" -ForegroundColor Gray
Write-Host ""

# Verificar se dotnet-ef está instalado
Write-Host "Verificando dotnet-ef..." -ForegroundColor Cyan
$efInstalled = dotnet tool list -g | Select-String "dotnet-ef"

if (-not $efInstalled) {
    Write-Host "Instalando dotnet-ef..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
    if ($LASTEXITCODE -ne 0) {
        Write-Host "✗ Erro ao instalar dotnet-ef" -ForegroundColor Red
        exit 1
    }
    Write-Host "✓ dotnet-ef instalado" -ForegroundColor Green
} else {
    Write-Host "✓ dotnet-ef já está instalado" -ForegroundColor Green
}

Write-Host ""

# Verificar se o SQL Server está acessível
Write-Host "Verificando conexão com SQL Server..." -ForegroundColor Cyan
$container = docker ps --filter "name=venice-sqlserver" --format "{{.Names}}"

if ($container -ne "venice-sqlserver") {
    Write-Host "✗ Container sqlserver não está rodando!" -ForegroundColor Red
    Write-Host "Execute: docker compose up -d sqlserver" -ForegroundColor Yellow
    exit 1
}

Write-Host "✓ Container sqlserver está rodando" -ForegroundColor Green

# Testar conexão
$testResult = docker exec venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -Q "SELECT 1" 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ SQL Server não está respondendo. Aguarde alguns segundos e tente novamente." -ForegroundColor Red
    exit 1
}

Write-Host "✓ SQL Server está acessível" -ForegroundColor Green
Write-Host ""

# Executar migrations
Write-Host "Executando migrations..." -ForegroundColor Cyan
Write-Host ""

dotnet ef database update

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "✓ Migrations aplicadas com sucesso!" -ForegroundColor Green
    Write-Host ""
    
    # Verificar se a tabela foi criada
    Write-Host "Verificando se a tabela Pedidos foi criada..." -ForegroundColor Cyan
    $tableCheck = docker exec venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -d VeniceOrders -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Pedidos'" -h -1 2>&1
    
    if ($tableCheck -match "1") {
        Write-Host "✓ Tabela Pedidos criada com sucesso!" -ForegroundColor Green
    } else {
        Write-Host "⚠ Tabela Pedidos não foi encontrada. Verifique os logs acima." -ForegroundColor Yellow
    }
} else {
    Write-Host ""
    Write-Host "✗ Erro ao aplicar migrations" -ForegroundColor Red
    Write-Host ""
    Write-Host "Possíveis soluções:" -ForegroundColor Yellow
    Write-Host "1. Verifique se o SQL Server está totalmente iniciado (aguarde 30-60 segundos)" -ForegroundColor White
    Write-Host "2. Verifique a connection string em appsettings.Development.json" -ForegroundColor White
    Write-Host "3. Verifique os logs: docker compose logs sqlserver" -ForegroundColor White
    exit 1
}

