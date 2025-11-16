# Script para verificar conexão com SQL Server

Write-Host "Verificando conexão com SQL Server..." -ForegroundColor Yellow
Write-Host ""

# Ler a connection string do appsettings.Development.json
$appsettingsPath = Join-Path $PSScriptRoot "..\src\Venice.Orders.Api\appsettings.Development.json"

if (Test-Path $appsettingsPath) {
    $appsettings = Get-Content $appsettingsPath | ConvertFrom-Json
    $connectionString = $appsettings.ConnectionStrings.SqlServer
    
    Write-Host "Connection String encontrada:" -ForegroundColor Cyan
    Write-Host $connectionString -ForegroundColor Gray
    Write-Host ""
    
    # Extrair informações da connection string
    if ($connectionString -match "Server=([^;]+)") {
        $server = $matches[1]
        Write-Host "Servidor: $server" -ForegroundColor Cyan
    }
    
    if ($connectionString -match "Database=([^;]+)") {
        $database = $matches[1]
        Write-Host "Banco de Dados: $database" -ForegroundColor Cyan
    }
    
    Write-Host ""
} else {
    Write-Host "Arquivo appsettings.Development.json não encontrado!" -ForegroundColor Red
    exit 1
}

# Verificar se SQL Server está rodando
Write-Host "Verificando se SQL Server está acessível..." -ForegroundColor Yellow

try {
    # Tentar conectar usando sqlcmd (se disponível)
    $sqlcmdPath = Get-Command sqlcmd -ErrorAction SilentlyContinue
    
    if ($sqlcmdPath) {
        Write-Host "Testando conexão com sqlcmd..." -ForegroundColor Cyan
        $result = sqlcmd -S $server -Q "SELECT @@VERSION" -E 2>&1
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✓ SQL Server está acessível!" -ForegroundColor Green
        } else {
            Write-Host "✗ Não foi possível conectar ao SQL Server" -ForegroundColor Red
            Write-Host $result -ForegroundColor Red
        }
    } else {
        Write-Host "sqlcmd não encontrado. Verificando porta 1433..." -ForegroundColor Yellow
        
        # Tentar verificar se a porta está aberta
        $tcpClient = New-Object System.Net.Sockets.TcpClient
        try {
            $tcpClient.Connect($server, 1433)
            Write-Host "✓ Porta 1433 está aberta!" -ForegroundColor Green
            $tcpClient.Close()
        } catch {
            Write-Host "✗ Porta 1433 não está acessível" -ForegroundColor Red
            Write-Host "  Erro: $_" -ForegroundColor Gray
        }
    }
} catch {
    Write-Host "Erro ao verificar SQL Server: $_" -ForegroundColor Red
}

Write-Host ""
Write-Host "Soluções possíveis:" -ForegroundColor Yellow
Write-Host "1. Verifique se o SQL Server está rodando" -ForegroundColor White
Write-Host "2. Se estiver usando Docker, execute: docker compose up -d sqlserver" -ForegroundColor White
Write-Host "3. Verifique a connection string no appsettings.Development.json" -ForegroundColor White
Write-Host "4. Se o SQL Server estiver em outra máquina, verifique firewall e rede" -ForegroundColor White

