# Script para aguardar SQL Server estar pronto

Write-Host "Aguardando SQL Server estar pronto..." -ForegroundColor Yellow
Write-Host ""

$maxAttempts = 30
$delay = 2

for ($i = 1; $i -le $maxAttempts; $i++) {
    Write-Host "Tentativa $i/$maxAttempts..." -ForegroundColor Cyan -NoNewline
    
    # Testar conexão dentro do container
    $result = docker exec venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -Q "SELECT 1" 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host " ✓ SQL Server está pronto!" -ForegroundColor Green
        Write-Host ""
        Write-Host "Agora você pode executar: dotnet ef database update" -ForegroundColor Green
        exit 0
    } else {
        Write-Host " (aguardando...)" -ForegroundColor Yellow
        Start-Sleep -Seconds $delay
    }
}

Write-Host ""
Write-Host "✗ SQL Server não ficou pronto após $($maxAttempts * $delay) segundos" -ForegroundColor Red
Write-Host "Verifique os logs: docker compose logs sqlserver" -ForegroundColor Yellow

