# Script para executar migrations do banco de dados

Write-Host "Executando migrations do banco de dados..." -ForegroundColor Yellow
Write-Host ""

# Navegar para o diretório da API
$apiPath = Join-Path $PSScriptRoot "..\src\Venice.Orders.Api"
Set-Location $apiPath

# Verificar se dotnet-ef está instalado
Write-Host "Verificando se dotnet-ef está instalado..." -ForegroundColor Cyan
$efInstalled = dotnet tool list -g | Select-String "dotnet-ef"

if (-not $efInstalled) {
    Write-Host "Instalando dotnet-ef..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
}

# Executar migrations
Write-Host ""
Write-Host "Executando migrations..." -ForegroundColor Cyan
dotnet ef database update

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "Migrations executadas com sucesso!" -ForegroundColor Green
} else {
    Write-Host ""
    Write-Host "Erro ao executar migrations. Verifique:" -ForegroundColor Red
    Write-Host "1. SQL Server está rodando" -ForegroundColor Yellow
    Write-Host "2. Connection string está correta no appsettings.Development.json" -ForegroundColor Yellow
    Write-Host "3. Usuário tem permissões para criar tabelas" -ForegroundColor Yellow
}

