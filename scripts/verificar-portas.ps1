# Script para verificar quais processos estão usando as portas 5000 e 5001

Write-Host "Verificando portas 5000 e 5001..." -ForegroundColor Yellow
Write-Host ""

# Porta 5000
Write-Host "=== Porta 5000 (HTTP) ===" -ForegroundColor Cyan
$port5000 = netstat -ano | findstr :5000
if ($port5000) {
    Write-Host $port5000 -ForegroundColor Red
    $pid5000 = ($port5000 | Select-String "LISTENING\s+(\d+)").Matches.Groups[1].Value
    if ($pid5000) {
        $process = Get-Process -Id $pid5000 -ErrorAction SilentlyContinue
        if ($process) {
            Write-Host "Processo: $($process.ProcessName) (PID: $pid5000)" -ForegroundColor Yellow
            Write-Host "Caminho: $($process.Path)" -ForegroundColor Gray
        }
    }
} else {
    Write-Host "Porta 5000 está livre" -ForegroundColor Green
}

Write-Host ""

# Porta 5001
Write-Host "=== Porta 5001 (HTTPS) ===" -ForegroundColor Cyan
$port5001 = netstat -ano | findstr :5001
if ($port5001) {
    Write-Host $port5001 -ForegroundColor Red
    $pid5001 = ($port5001 | Select-String "LISTENING\s+(\d+)").Matches.Groups[1].Value
    if ($pid5001) {
        $process = Get-Process -Id $pid5001 -ErrorAction SilentlyContinue
        if ($process) {
            Write-Host "Processo: $($process.ProcessName) (PID: $pid5001)" -ForegroundColor Yellow
            Write-Host "Caminho: $($process.Path)" -ForegroundColor Gray
        }
    }
} else {
    Write-Host "Porta 5001 está livre" -ForegroundColor Green
}

Write-Host ""
Write-Host "Para encerrar um processo, use:" -ForegroundColor Yellow
Write-Host "taskkill /PID <PID> /F" -ForegroundColor White

