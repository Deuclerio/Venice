# Script para testar conexão com SQL Server no Docker

Write-Host "Testando conexão com SQL Server no Docker..." -ForegroundColor Yellow
Write-Host ""

# Verificar se o container está rodando
Write-Host "Verificando se o container sqlserver está rodando..." -ForegroundColor Cyan
$container = docker ps --filter "name=venice-sqlserver" --format "{{.Names}}"

if ($container -eq "venice-sqlserver") {
    Write-Host "✓ Container sqlserver está rodando" -ForegroundColor Green
} else {
    Write-Host "✗ Container sqlserver NÃO está rodando!" -ForegroundColor Red
    Write-Host "Execute: docker compose up -d sqlserver" -ForegroundColor Yellow
    exit 1
}

Write-Host ""

# Testar conexão usando sqlcmd dentro do container
Write-Host "Testando conexão dentro do container..." -ForegroundColor Cyan
$result = docker exec venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -Q "SELECT @@VERSION" 2>&1

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ SQL Server está respondendo dentro do container" -ForegroundColor Green
} else {
    Write-Host "✗ SQL Server não está respondendo" -ForegroundColor Red
    Write-Host $result -ForegroundColor Red
}

Write-Host ""

# Testar conexão do host (Windows) para o container
Write-Host "Testando conexão do Windows para o container..." -ForegroundColor Cyan
Write-Host "Connection String: Server=localhost,1433;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;Encrypt=False;" -ForegroundColor Gray
Write-Host ""

# Tentar usar sqlcmd se disponível
$sqlcmdPath = Get-Command sqlcmd -ErrorAction SilentlyContinue

if ($sqlcmdPath) {
    Write-Host "Testando com sqlcmd..." -ForegroundColor Cyan
    $testResult = sqlcmd -S localhost,1433 -U sa -P "YourStrong@Passw0rd" -Q "SELECT @@VERSION" -C 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Conexão do Windows para o container funcionou!" -ForegroundColor Green
    } else {
        Write-Host "✗ Não foi possível conectar do Windows" -ForegroundColor Red
        Write-Host $testResult -ForegroundColor Red
        Write-Host ""
        Write-Host "Solução: Use a connection string com porta explícita:" -ForegroundColor Yellow
        Write-Host "Server=localhost,1433;Database=VeniceOrders;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;Encrypt=False;" -ForegroundColor White
    }
} else {
    Write-Host "sqlcmd não encontrado. Testando porta TCP..." -ForegroundColor Yellow
    
    # Testar se a porta está aberta
    $tcpClient = New-Object System.Net.Sockets.TcpClient
    try {
        $tcpClient.Connect("localhost", 1433)
        Write-Host "✓ Porta 1433 está aberta e acessível" -ForegroundColor Green
        $tcpClient.Close()
    } catch {
        Write-Host "✗ Porta 1433 não está acessível" -ForegroundColor Red
        Write-Host "  Erro: $_" -ForegroundColor Gray
    }
}

Write-Host ""
Write-Host "Se a conexão não funcionar, tente:" -ForegroundColor Yellow
Write-Host "1. Reiniciar o container: docker compose restart sqlserver" -ForegroundColor White
Write-Host "2. Verificar logs: docker compose logs sqlserver" -ForegroundColor White
Write-Host "3. Aguardar mais tempo (SQL Server pode levar 30-60 segundos para iniciar)" -ForegroundColor White

