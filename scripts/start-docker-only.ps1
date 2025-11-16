# Script para iniciar apenas os serviços Docker (sem executar a aplicação)
param(
    [switch]$Build
)

$ErrorActionPreference = "Stop"

# Obter o diretório raiz do projeto (onde está o docker-compose.yml)
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = Split-Path -Parent $scriptDir

# Função para verificar se o Docker está rodando
function Test-DockerRunning {
    try {
        docker info | Out-Null
        return $true
    }
    catch {
        return $false
    }
}

# Função para verificar se os serviços estão rodando
function Test-ServicesRunning {
    $services = @("venice-sqlserver", "venice-mongodb", "venice-redis", "venice-rabbitmq")
    $running = 0
    
    foreach ($service in $services) {
        $containerStatus = docker ps --filter "name=$service" --format "{{.Status}}" 2>$null
        if ($containerStatus -and $containerStatus -like "Up*") {
            $running++
            Write-Host "  ✓ $service está rodando" -ForegroundColor Green
        }
        else {
            Write-Host "  ✗ $service não está rodando" -ForegroundColor Yellow
        }
    }
    
    return $running -eq $services.Count
}

# Função para verificar se os containers existem (mesmo parados)
function Test-ContainersExist {
    $services = @("venice-sqlserver", "venice-mongodb", "venice-redis", "venice-rabbitmq")
    $existing = 0
    
    foreach ($service in $services) {
        $container = docker ps -a --filter "name=$service" --format "{{.Names}}" 2>$null
        if ($container -eq $service) {
            $existing++
        }
    }
    
    return $existing -eq $services.Count
}

# Verificar se o Docker está instalado e rodando
if (-not (Test-DockerRunning)) {
    Write-Host "Docker não está rodando. Por favor, inicie o Docker Desktop e tente novamente." -ForegroundColor Red
    exit 1
}

Write-Host "`n=== Iniciando Serviços Docker ===" -ForegroundColor Cyan

# Mudar para o diretório raiz onde está o docker-compose.yml
Push-Location $projectRoot

try {
    # Se os containers existem mas estão parados, iniciá-los
    if (Test-ContainersExist) {
        Write-Host "Containers existem. Verificando status..." -ForegroundColor Yellow
        $servicesRunning = Test-ServicesRunning
        
        if (-not $servicesRunning) {
            Write-Host "Iniciando containers parados..." -ForegroundColor Yellow
            docker compose start
            
            if ($LASTEXITCODE -ne 0) {
                Write-Host "Erro ao iniciar containers. Tentando docker compose up..." -ForegroundColor Yellow
            }
        }
    }
    
    # Garantir que todos os serviços estejam rodando
    if ($Build) {
        Write-Host "Construindo e iniciando serviços..." -ForegroundColor Yellow
        docker compose up -d --build
    }
    else {
        Write-Host "Iniciando serviços..." -ForegroundColor Yellow
        docker compose up -d
    }
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Erro ao iniciar serviços Docker. Verifique os logs." -ForegroundColor Red
        Pop-Location
        exit 1
    }
    
    Write-Host "`nAguardando serviços iniciarem..." -ForegroundColor Yellow
    
    # Aguardar até 120 segundos para os serviços ficarem prontos
    $maxWait = 120
    $elapsed = 0
    $interval = 5
    
    while ($elapsed -lt $maxWait) {
        Start-Sleep -Seconds $interval
        $elapsed += $interval
        
        Write-Host "Verificando status dos serviços... ($elapsed/$maxWait segundos)" -ForegroundColor Gray
        $servicesRunning = Test-ServicesRunning
        
        if ($servicesRunning) {
            Write-Host "`n✓ Todos os serviços Docker estão rodando!" -ForegroundColor Green
            break
        }
    }
    
    if (-not $servicesRunning) {
        Write-Host "`n⚠ Aviso: Alguns serviços podem não estar prontos ainda." -ForegroundColor Yellow
        Write-Host "Verifique o status com: docker compose ps" -ForegroundColor Yellow
    }
    else {
        # Verificar se o SQL Server está realmente pronto
        Write-Host "`nVerificando se SQL Server está pronto para conexões..." -ForegroundColor Cyan
        $sqlReady = $false
        $sqlMaxWait = 60
        $sqlElapsed = 0
        
        while ($sqlElapsed -lt $sqlMaxWait -and -not $sqlReady) {
            try {
                $result = docker exec venice-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -Q "SELECT 1" -h -1 2>&1
                if ($LASTEXITCODE -eq 0) {
                    $sqlReady = $true
                    Write-Host "✓ SQL Server está pronto para conexões!" -ForegroundColor Green
                }
            }
            catch {
                # Ignorar erros e continuar tentando
            }
            
            if (-not $sqlReady) {
                Start-Sleep -Seconds 2
                $sqlElapsed += 2
                Write-Host "  Aguardando SQL Server... ($sqlElapsed/$sqlMaxWait segundos)" -ForegroundColor Gray
            }
        }
    }
}
catch {
    Write-Host "Erro ao executar docker compose: $_" -ForegroundColor Red
    Pop-Location
    exit 1
}
finally {
    Pop-Location
}

Write-Host "`n=== Informações dos Serviços ===" -ForegroundColor Cyan
Write-Host "API: http://localhost:5000" -ForegroundColor Cyan
Write-Host "Swagger UI: http://localhost:5000/swagger" -ForegroundColor Cyan
Write-Host "RabbitMQ Management: http://localhost:15672 (guest/guest)" -ForegroundColor Cyan
Write-Host "SQL Server: localhost:1433" -ForegroundColor Cyan
Write-Host "MongoDB: localhost:27017" -ForegroundColor Cyan
Write-Host "Redis: localhost:6379" -ForegroundColor Cyan
Write-Host "`nPara executar a aplicação, use: .\scripts\start-with-docker.ps1 -NoDocker" -ForegroundColor Yellow
Write-Host "Ou execute: dotnet run (na pasta src/Venice.Orders.Api)" -ForegroundColor Yellow

