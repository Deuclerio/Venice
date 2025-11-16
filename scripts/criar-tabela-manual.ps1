# Script para criar a tabela Pedidos manualmente via SQL

Write-Host "=== Criar Tabela Pedidos Manualmente ===" -ForegroundColor Cyan
Write-Host ""

# Verificar se o container está rodando
$container = docker ps --filter "name=venice-sqlserver" --format "{{.Names}}"

if ($container -ne "venice-sqlserver") {
    Write-Host "✗ Container sqlserver não está rodando!" -ForegroundColor Red
    Write-Host "Execute: docker compose up -d sqlserver" -ForegroundColor Yellow
    exit 1
}

Write-Host "✓ Container sqlserver está rodando" -ForegroundColor Green
Write-Host ""

# SQL para criar a tabela
$createTableSql = @"
USE VeniceOrders;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Pedidos')
BEGIN
    CREATE TABLE [dbo].[Pedidos] (
        [Id] uniqueidentifier NOT NULL,
        [ClienteId] uniqueidentifier NOT NULL,
        [Data] datetime2 NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_Pedidos] PRIMARY KEY ([Id])
    );
    PRINT 'Tabela Pedidos criada com sucesso!';
END
ELSE
BEGIN
    PRINT 'Tabela Pedidos já existe.';
END
GO
"@

Write-Host "Criando tabela Pedidos..." -ForegroundColor Cyan

# Salvar SQL em arquivo temporário
$tempFile = [System.IO.Path]::GetTempFileName() + ".sql"
$createTableSql | Out-File -FilePath $tempFile -Encoding UTF8

# Executar SQL (usando mssql-tools18 para SQL Server 2022)
$result = docker exec -i venice-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -C -i $tempFile 2>&1

# Remover arquivo temporário
Remove-Item $tempFile -ErrorAction SilentlyContinue

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "✓ Tabela Pedidos criada com sucesso!" -ForegroundColor Green
    Write-Host ""
    
    # Verificar se foi criada
    Write-Host "Verificando tabela..." -ForegroundColor Cyan
    $check = docker exec venice-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -C -d VeniceOrders -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Pedidos'" -h -1 2>&1
    
    if ($check -match "1") {
        Write-Host "✓ Tabela Pedidos confirmada no banco de dados!" -ForegroundColor Green
    }
} else {
    Write-Host ""
    Write-Host "✗ Erro ao criar tabela" -ForegroundColor Red
    Write-Host $result -ForegroundColor Red
}

Write-Host ""
Write-Host "Resultado:" -ForegroundColor Yellow
Write-Host $result

