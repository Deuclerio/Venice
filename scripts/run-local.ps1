# Script para executar localmente (Windows PowerShell)
Write-Host "Iniciando serviços Docker..." -ForegroundColor Green
docker compose up -d

Write-Host "Aguardando serviços iniciarem..." -ForegroundColor Yellow
Start-Sleep -Seconds 30

Write-Host "Serviços iniciados!" -ForegroundColor Green
Write-Host "API disponível em: http://localhost:5000" -ForegroundColor Cyan
Write-Host "Swagger UI: http://localhost:5000/swagger" -ForegroundColor Cyan
Write-Host "RabbitMQ Management: http://localhost:15672 (guest/guest)" -ForegroundColor Cyan

